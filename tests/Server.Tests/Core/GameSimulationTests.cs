using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Tests.Core;

public sealed class GameSimulationTests
{
    private static readonly SimulationSettings Settings = new(TimeSpan.FromMilliseconds(600), 100, 3);

    [Fact]
    public void LoadOrCreate_WithoutSave_StartsAtTickZero()
    {
        var simulation = Create(new InMemorySaveRepository());

        Assert.Equal(0, simulation.CurrentTick);
        Assert.False(simulation.LoadedFromSave);
        Assert.Equal(new GameLoadedMessage(0, false), simulation.CreateLoadedMessage());
    }

    [Fact]
    public void LoadOrCreate_WithSave_ResumesFromSavedTick()
    {
        var repository = new InMemorySaveRepository(new SaveData(250, DateTimeOffset.UnixEpoch));

        var simulation = Create(repository);

        Assert.Equal(250, simulation.CurrentTick);
        Assert.Equal(new GameLoadedMessage(250, true), simulation.CreateLoadedMessage());
    }

    [Fact]
    public void LoadOrCreate_UnreadableSave_ThrowsInsteadOfStartingNewWorld()
    {
        // Regression guard: a fresh world would autosave over the player's real progress.
        var repository = new InMemorySaveRepository { FailLoads = true };

        Assert.Throws<PersistenceException>(() => Create(repository));
        Assert.Empty(repository.Saves);
    }

    [Fact]
    public void ProcessTick_AdvancesTickAndBroadcastsState()
    {
        var simulation = Create(new InMemorySaveRepository());

        var messages = simulation.ProcessTick();

        Assert.Equal(1, simulation.CurrentTick);
        Assert.Equal(new WorldStateMessage(1), messages[^1]);
    }

    [Fact]
    public void ProcessTick_SaveRequest_SavesBeforeStateOutput()
    {
        var repository = new InMemorySaveRepository();
        var simulation = Create(repository);
        simulation.Enqueue(new RequestSaveCommand());

        var messages = simulation.ProcessTick();

        Assert.Equal(new SaveResultMessage(true, 1, null), messages[0]);
        Assert.Equal(new WorldStateMessage(1), messages[1]);
        Assert.Single(repository.Saves);
    }

    [Fact]
    public void ProcessTick_CommandsOnlyApplyToOneTick()
    {
        var repository = new InMemorySaveRepository();
        var simulation = Create(repository);
        simulation.Enqueue(new RequestSaveCommand());

        simulation.ProcessTick();
        simulation.ProcessTick();

        Assert.Single(repository.Saves);
    }

    [Fact]
    public void ProcessTick_OverCommandLimit_DropsExtraAndWarns()
    {
        var logger = new RecordingLogger();
        var simulation = Create(new InMemorySaveRepository(), logger);
        for (int i = 0; i < 5; i++)
            simulation.Enqueue(new RequestSaveCommand());

        simulation.ProcessTick();

        Assert.Contains(logger.Warnings, w => w.Contains("dropped 2 commands"));
    }

    [Fact]
    public void Enqueue_Null_Throws()
    {
        var simulation = Create(new InMemorySaveRepository());

        Assert.Throws<ArgumentNullException>(() => simulation.Enqueue(null!));
    }

    private static GameSimulation Create(ISaveRepository repository, RecordingLogger? logger = null) =>
        GameSimulation.LoadOrCreate(repository, logger ?? new RecordingLogger(), FixedTimeProvider.Default, Settings);
}
