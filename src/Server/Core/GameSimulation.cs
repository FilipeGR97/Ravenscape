using Ravenscape.Server.Persistence;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;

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

    private GameSimulation(WorldState world, SaveSystem saveSystem, IGameLogger logger, int maxCommandsPerTick, bool loadedFromSave)
    {
        _world = world;
        _saveSystem = saveSystem;
        _logger = logger;
        _maxCommandsPerTick = maxCommandsPerTick;
        LoadedFromSave = loadedFromSave;
        _pipeline = new TickPipeline(new ITickSystem[] { saveSystem, new StateBroadcastSystem() });
    }

    public long CurrentTick => _world.CurrentTick;

    public bool LoadedFromSave { get; }

    /// <exception cref="PersistenceException">
    /// The save exists but is unreadable. Deliberately not handled here: starting a fresh
    /// world would autosave over the player's real progress.
    /// </exception>
    public static GameSimulation LoadOrCreate(
        ISaveRepository repository,
        IGameLogger logger,
        TimeProvider timeProvider,
        SimulationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.MaxCommandsPerTick < 1)
            throw new ArgumentOutOfRangeException(nameof(settings), "MaxCommandsPerTick must be at least 1.");

        SaveData? save = repository.Load();
        var world = save is null ? new WorldState() : new WorldState(save.WorldTick);
        logger.Info(save is null
            ? "No save found. Starting a new world."
            : $"Save loaded at tick {save.WorldTick} (saved {save.SavedAtUtc:O}).");

        var saveSystem = new SaveSystem(repository, logger, timeProvider, settings.AutosaveIntervalTicks);
        return new GameSimulation(world, saveSystem, logger, settings.MaxCommandsPerTick, save is not null);
    }

    public GameLoadedMessage CreateLoadedMessage() => new(_world.CurrentTick, LoadedFromSave);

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

    private ClientCommand[] TakeAcceptedCommands()
    {
        int dropped = _pendingCommands.Count - _maxCommandsPerTick;
        if (dropped > 0)
            _logger.Warning($"Tick {_world.CurrentTick}: dropped {dropped} commands over the per-tick limit of {_maxCommandsPerTick}.");

        var accepted = _pendingCommands.Take(_maxCommandsPerTick).ToArray();
        _pendingCommands.Clear();
        return accepted;
    }
}
