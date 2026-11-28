using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Persistence;

public sealed class SaveSystemTests
{
    [Fact]
    public void Process_OnAutosaveInterval_Saves()
    {
        var repository = new InMemorySaveRepository();
        var system = CreateSystem(repository, new RecordingLogger(), interval: 10);

        var context = Context(tick: 20);
        system.Process(context);

        Assert.Equal(new SaveData(20, FixedTimeProvider.Default.GetUtcNow(), new TilePosition(1, 1)), Assert.Single(repository.Saves));
        Assert.Equal(new SaveResultMessage(true, 20, null), Assert.Single(context.Outbound));
    }

    [Fact]
    public void Process_OffInterval_WithoutRequest_DoesNotSave()
    {
        var repository = new InMemorySaveRepository();
        var system = CreateSystem(repository, new RecordingLogger(), interval: 10);

        var context = Context(tick: 21);
        system.Process(context);

        Assert.Empty(repository.Saves);
        Assert.Empty(context.Outbound);
    }

    [Fact]
    public void Process_MultipleRequestsInOneTick_SavesOnce()
    {
        var repository = new InMemorySaveRepository();
        var system = CreateSystem(repository, new RecordingLogger(), interval: 10);

        system.Process(Context(tick: 3, new RequestSaveCommand(), new RequestSaveCommand()));

        Assert.Single(repository.Saves);
    }

    [Fact]
    public void SaveNow_WhenRepositoryFails_ReportsAndLogsError()
    {
        var logger = new RecordingLogger();
        var system = CreateSystem(new InMemorySaveRepository { FailSaves = true }, logger, interval: 10);

        var result = system.SaveNow(TestWorlds.State(5));

        Assert.False(result.Success);
        Assert.Equal(5, result.WorldTick);
        Assert.False(string.IsNullOrWhiteSpace(result.Error));
        Assert.Single(logger.Errors);
    }

    [Fact]
    public void Constructor_IntervalBelowOne_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CreateSystem(new InMemorySaveRepository(), new RecordingLogger(), interval: 0));
    }

    private static SaveSystem CreateSystem(ISaveRepository repository, RecordingLogger logger, int interval) =>
        new(repository, logger, FixedTimeProvider.Default, interval);

    private static TickContext Context(long tick, params ClientCommand[] commands) =>
        new(TestWorlds.State(tick), commands);
}
