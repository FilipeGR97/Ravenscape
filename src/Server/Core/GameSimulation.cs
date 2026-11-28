using Ravenscape.Server.Skills;
using Ravenscape.Shared.Data;
using Ravenscape.Server.Npcs;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Players;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Core;

/// <summary>
/// The authoritative game simulation. Single-threaded and engine-free: whoever hosts it
/// (embedded thread now, dedicated server later) calls <see cref="ProcessTick"/> once per tick.
/// </summary>
public sealed class GameSimulation
{
    private readonly WorldState _world;
    private readonly TickPipeline _pipeline;
    private readonly SaveSystem _saveSystem;
    private readonly IGameLogger _logger;
    private readonly int _maxCommandsPerTick;
    private readonly List<ClientCommand> _pendingCommands = new();

    private GameSimulation(WorldState world, TickPipeline pipeline, SaveSystem saveSystem, IGameLogger logger, int maxCommandsPerTick, bool loadedFromSave)
    {
        _world = world;
        _pipeline = pipeline;
        _saveSystem = saveSystem;
        _logger = logger;
        _maxCommandsPerTick = maxCommandsPerTick;
        LoadedFromSave = loadedFromSave;
    }

    public long CurrentTick => _world.CurrentTick;

    public bool LoadedFromSave { get; }

    /// <summary>
    /// Live world state. Only for the simulation thread and for tests; other code must
    /// go through commands and messages, never touch this from another thread.
    /// </summary>
    public WorldState World => _world;

    /// <exception cref="PersistenceException">
    /// The save exists but is unreadable. Deliberately not handled here: starting a fresh
    /// world would autosave over the player's real progress.
    /// </exception>
    public static GameSimulation LoadOrCreate(
        ISaveRepository repository,
        IGameLogger logger,
        TimeProvider timeProvider,
        SimulationSettings settings,
        GameContent content,
        Random random)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(random);
        if (settings.MaxCommandsPerTick < 1)
            throw new ArgumentOutOfRangeException(nameof(settings), "MaxCommandsPerTick must be at least 1.");

        SaveData? save = repository.Load();
        logger.Info(save is null
            ? "No save found. Starting a new world."
            : $"Save loaded at tick {save.WorldTick} (saved {save.SavedAtUtc:O}).");

        var start = ChoosePlayerStart(save, content.Map, logger);
        var character = CharacterSnapshots.FromSave(save?.Character, content, logger);
        var world = new WorldState(content, start, WorldRules.DefaultPlayerName, character, save?.WorldTick ?? 0);
        var saveSystem = new SaveSystem(repository, logger, timeProvider, settings.AutosaveIntervalTicks);
        var pipeline = new TickPipeline(new ITickSystem[]
        {
            new PlayerCommandSystem(),
            new MovementSystem(),
            new DoorSystem(),
            new BotSystem(world, random),
            new WorldObjectsSystem(),
            new GatheringSystem(random),
            new FiremakingSystem(random),
            saveSystem,
            new StateBroadcastSystem(),
        });

        return new GameSimulation(world, pipeline, saveSystem, logger, settings.MaxCommandsPerTick, save is not null);
    }

    public GameLoadedMessage CreateLoadedMessage() =>
        new(_world.CurrentTick, LoadedFromSave, _world.Map.Id, _world.Player.Id);

    public void Enqueue(ClientCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        _pendingCommands.Add(command);
    }

    /// <summary>Advances the world by one tick: inputs, then every system in phase order.</summary>
    public IReadOnlyList<ServerMessage> ProcessTick()
    {
        _world.AdvanceTick();
        var context = new TickContext(_world, TakeAcceptedCommands());
        _pipeline.Run(context);
        return context.Outbound;
    }

    public SaveResultMessage SaveNow() => _saveSystem.SaveNow(_world);

    /// <summary>
    /// Saved position if it is still a floor tile. Doors always load closed, so a player saved
    /// in a doorway goes to a free tile beside it. Anything else (map changed) goes to spawn.
    /// </summary>
    private static TilePosition ChoosePlayerStart(SaveData? save, WorldMap map, IGameLogger logger)
    {
        if (save?.PlayerPosition is not { } saved)
            return map.PlayerSpawn;

        // Objects (trees, rocks) block their tile; the map may have gained one where the player stood.
        var objectTiles = map.Objects.Select(o => o.Position).ToHashSet();
        bool IsFree(TilePosition tile) => map.Collision.IsWalkable(tile) && !objectTiles.Contains(tile);

        if (IsFree(saved))
            return saved;

        if (map.Collision.GetTile(saved) == TileKind.Door)
        {
            foreach (var direction in Direction.All)
            {
                var beside = saved.Step(direction);
                if (IsFree(beside))
                    return beside;
            }
        }

        logger.Warning($"Saved position {saved} is not walkable on map '{map.Id}'. Moving the player to spawn {map.PlayerSpawn}.");
        return map.PlayerSpawn;
    }

    private ClientCommand[] TakeAcceptedCommands()
    {
        int dropped = _pendingCommands.Count - _maxCommandsPerTick;
        if (dropped > 0)
            _logger.Warning($"Tick {_world.CurrentTick}: dropped {dropped} commands over the per-tick limit of {_maxCommandsPerTick}.");

        // Keep the newest: the player's latest intent is the one that should survive a flood.
        var accepted = _pendingCommands.TakeLast(_maxCommandsPerTick).ToArray();
        _pendingCommands.Clear();
        return accepted;
    }
}
