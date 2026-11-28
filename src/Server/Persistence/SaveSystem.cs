using Ravenscape.Server.Core;
using Ravenscape.Server.Players;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Persistence;

/// <summary>Autosaves on an interval and on request. A failed save is always logged and reported to the client.</summary>
public sealed class SaveSystem : ITickSystem
{
    private readonly ISaveRepository _repository;
    private readonly IGameLogger _logger;
    private readonly TimeProvider _timeProvider;
    private readonly int _autosaveIntervalTicks;

    public SaveSystem(ISaveRepository repository, IGameLogger logger, TimeProvider timeProvider, int autosaveIntervalTicks)
    {
        if (autosaveIntervalTicks < 1)
            throw new ArgumentOutOfRangeException(nameof(autosaveIntervalTicks), autosaveIntervalTicks, "Must be at least 1.");

        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _autosaveIntervalTicks = autosaveIntervalTicks;
    }

    public TickPhase Phase => TickPhase.Saves;

    public void Process(TickContext context)
    {
        bool requested = context.Commands.Any(command => command is RequestSaveCommand);
        bool autosaveDue = context.Tick % _autosaveIntervalTicks == 0;
        if (requested || autosaveDue)
            context.Emit(SaveNow(context.World));
    }

    public SaveResultMessage SaveNow(WorldState world)
    {
        ArgumentNullException.ThrowIfNull(world);
        try
        {
            _repository.Save(new SaveData(
                world.CurrentTick,
                _timeProvider.GetUtcNow(),
                world.Player.Position,
                CharacterSnapshots.ToSave(world.Character)));
            _logger.Info($"Game saved at tick {world.CurrentTick}.");
            return new SaveResultMessage(true, world.CurrentTick, null);
        }
        catch (PersistenceException ex)
        {
            _logger.Error($"Save failed at tick {world.CurrentTick}. Progress since the last successful save is at risk.", ex);
            return new SaveResultMessage(false, world.CurrentTick, ex.Message);
        }
    }
}
