using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Tests.Core;

public sealed class SimulationHostTests
{
    // Autosave effectively off, so every save in these tests is one the test caused.
    private static readonly SimulationSettings FastSettings = new(TimeSpan.FromMilliseconds(10), int.MaxValue, 50);
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task Start_SendsLoadedMessageThenTicks()
    {
        using var host = CreateHost(new InMemorySaveRepository(), out _);
        host.Start();

        var messages = await CollectUntilAsync(host, m => m is WorldStateMessage { WorldTick: >= 3 });

        Assert.IsType<GameLoadedMessage>(messages[0]);
        Assert.False(((GameLoadedMessage)messages[0]).LoadedFromSave);
        Assert.True(host.IsRunning);
    }

    [Fact]
    public async Task Post_SaveRequest_IsProcessedOnSimulationThread()
    {
        var repository = new InMemorySaveRepository();
        using var host = CreateHost(repository, out _);
        host.Start();

        host.Post(new RequestSaveCommand());
        var messages = await CollectUntilAsync(host, m => m is SaveResultMessage);

        Assert.Contains(messages, m => m is SaveResultMessage { Success: true });
        Assert.NotEmpty(repository.Saves);
    }

    [Fact]
    public async Task Stop_PerformsFinalSaveAtCurrentTick()
    {
        var repository = new InMemorySaveRepository();
        var host = CreateHost(repository, out _);
        host.Start();
        await CollectUntilAsync(host, m => m is WorldStateMessage { WorldTick: >= 2 });

        host.Dispose();

        Assert.False(host.IsRunning);
        var finalSave = Assert.Single(repository.Saves);
        Assert.True(finalSave.WorldTick >= 2);
    }

    [Fact]
    public void Stop_CalledTwice_SavesOnce()
    {
        var repository = new InMemorySaveRepository();
        var host = CreateHost(repository, out _);
        host.Start();

        host.Stop();
        host.Stop();
        host.Dispose();

        Assert.Single(repository.Saves);
    }

    [Fact]
    public async Task FailedFinalSave_IsLoggedAndReported()
    {
        var repository = new InMemorySaveRepository { FailSaves = true };
        var host = CreateHost(repository, out var logger);
        host.Start();

        host.Dispose();
        var messages = await CollectUntilAsync(host, m => m is SaveResultMessage);

        Assert.Contains(messages, m => m is SaveResultMessage { Success: false });
        Assert.NotEmpty(logger.Errors);
    }

    [Fact]
    public async Task UnexpectedError_StopsWithoutSaving()
    {
        // Guards the promise in the CHANGELOG: a crashed world never overwrites the last good save.
        var repository = new InMemorySaveRepository { CrashOnSave = true };
        var host = CreateHost(repository, out var logger);
        host.Start();

        host.Post(new RequestSaveCommand());
        var messages = await CollectUntilAsync(host, m => m is SimulationFaultedMessage);
        repository.CrashOnSave = false;
        host.Dispose();

        Assert.True(host.IsFaulted);
        Assert.False(host.IsRunning);
        Assert.Empty(repository.Saves);
        Assert.DoesNotContain(messages, m => m is SaveResultMessage);
        Assert.Contains(logger.Errors, e => e.Contains("crashed"));
    }

    [Fact]
    public void Dispose_WithoutStart_DoesNotSave()
    {
        var repository = new InMemorySaveRepository();
        var host = CreateHost(repository, out _);

        host.Dispose();

        Assert.Empty(repository.Saves);
        Assert.Throws<InvalidOperationException>(host.Start);
    }

    [Fact]
    public void Start_Twice_Throws()
    {
        using var host = CreateHost(new InMemorySaveRepository(), out _);
        host.Start();

        Assert.Throws<InvalidOperationException>(host.Start);
    }

    [Fact]
    public void Post_AfterStop_IsIgnoredWithWarning()
    {
        var host = CreateHost(new InMemorySaveRepository(), out var logger);
        host.Start();
        host.Dispose();

        host.Post(new RequestSaveCommand());

        Assert.Contains(logger.Warnings, w => w.Contains("not running"));
    }

    private static SimulationHost CreateHost(InMemorySaveRepository repository, out RecordingLogger logger)
    {
        logger = new RecordingLogger();
        var simulation = GameSimulation.LoadOrCreate(
            repository, logger, FixedTimeProvider.Default, FastSettings, TestWorlds.RealContent.WithMap(TestWorlds.OpenField()), new Random(1));
        return new SimulationHost(simulation, logger, FastSettings.TickDuration);
    }

    private static async Task<List<ServerMessage>> CollectUntilAsync(SimulationHost host, Func<ServerMessage, bool> done)
    {
        var collected = new List<ServerMessage>();
        var deadline = DateTime.UtcNow + WaitTimeout;
        while (DateTime.UtcNow < deadline)
        {
            host.Drain(collected);
            if (collected.Any(done))
                return collected;
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }

        throw new TimeoutException($"Expected message not received. Got: {string.Join(", ", collected)}");
    }
}
