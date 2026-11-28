using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Integration.Tests;

/// <summary>Client-side view of the whole stack: IGameConnection -> embedded simulation -> SQLite file.</summary>
public sealed class LocalGameConnectionTests : IDisposable
{
    private static readonly SimulationSettings FastSettings = new(TimeSpan.FromMilliseconds(10), 1000, 50);
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ravenscape-it", Guid.NewGuid().ToString("N"));
    private readonly string _savePath;

    public LocalGameConnectionTests() => _savePath = Path.Combine(_directory, "saves", "ravenscape.db");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public async Task FirstRun_StartsNewWorld()
    {
        using var connection = Connect();

        var messages = await CollectUntilAsync(connection, m => m is WorldStateMessage);

        Assert.True(connection.IsConnected);
        var loaded = Assert.IsType<GameLoadedMessage>(messages[0]);
        Assert.False(loaded.LoadedFromSave);
        Assert.Equal("mundo", loaded.MapId);
    }

    [Fact]
    public async Task Disconnect_SavesAndNextSessionResumesFromSameTick()
    {
        long lastTickSeen;
        using (var first = Connect())
        {
            var messages = await CollectUntilAsync(first, m => m is WorldStateMessage { WorldTick: >= 5 });
            lastTickSeen = messages.OfType<WorldStateMessage>().Max(m => m.WorldTick);
        }

        using var second = Connect();
        var resumed = await CollectUntilAsync(second, m => m is GameLoadedMessage);

        var loaded = Assert.IsType<GameLoadedMessage>(resumed[0]);
        Assert.True(loaded.LoadedFromSave);
        Assert.True(loaded.WorldTick >= lastTickSeen, $"Resumed at {loaded.WorldTick}, but tick {lastTickSeen} was already seen.");
    }

    [Fact]
    public async Task RequestSave_WritesFileAndConfirms()
    {
        using var connection = Connect();

        connection.Send(new RequestSaveCommand());
        var messages = await CollectUntilAsync(connection, m => m is SaveResultMessage);

        var result = messages.OfType<SaveResultMessage>().First();
        Assert.True(result.Success, result.Error);
        Assert.Equal(result.WorldTick, new SqliteSaveRepository(_savePath).Load()?.WorldTick);
    }

    [Fact]
    public void CorruptSave_ConnectFailsAndFileIsNotOverwritten()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_savePath)!);
        byte[] garbage = "save quebrado"u8.ToArray();
        File.WriteAllBytes(_savePath, garbage);
        using var connection = NewConnection();

        Assert.Throws<PersistenceException>(connection.Connect);
        Assert.False(connection.IsConnected);
        Assert.Equal(garbage, File.ReadAllBytes(_savePath));
    }

    [Fact]
    public void SecondInstance_OnSameSave_IsRefusedWhileFirstIsOpen()
    {
        // Two open games would each save over the other's progress (item loss once inventory exists).
        using var first = Connect();
        using var second = NewConnection();

        Assert.Throws<PersistenceException>(second.Connect);
        Assert.True(first.IsConnected);
        Assert.False(second.IsConnected);
    }

    [Fact]
    public async Task SecondInstance_CanOpenAfterFirstCloses()
    {
        using (var first = Connect())
            await CollectUntilAsync(first, m => m is WorldStateMessage);

        using var second = Connect();

        Assert.True(second.IsConnected);
    }

    [Fact]
    public void FailedConnect_ReleasesSaveForRetry()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_savePath)!);
        File.WriteAllBytes(_savePath, "save quebrado"u8.ToArray());
        using var broken = NewConnection();
        Assert.Throws<PersistenceException>(broken.Connect);

        // The lock must not stay held after a failed attempt, or the player could never retry.
        using var lockAgain = new SqliteSaveRepository(_savePath).AcquireSessionLock();
    }

    [Fact]
    public void Send_BeforeConnect_Throws()
    {
        using var connection = NewConnection();

        Assert.Throws<InvalidOperationException>(() => connection.Send(new RequestSaveCommand()));
    }

    [Fact]
    public async Task CuttingTreesInTheRealWorld_LogsAndXpSurviveAReconnect()
    {
        // End to end on the shipped data: a real pine from data/world/mundo.json, the real save file.
        var spawn = TestContent.World.Map.PlayerSpawn;
        var pine = TestContent.World.Map.Objects
            .Where(o => o.TypeId == "tree_pine")
            .OrderBy(o => o.Position.ChebyshevDistanceTo(spawn))
            .First().Position;
        using (var first = Connect())
        {
            first.Send(new GatherCommand(pine));
            await CollectUntilAsync(first, m => m is XpGainedMessage { SkillId: "woodcutting" });
        }

        using var second = Connect();
        var messages = await CollectUntilAsync(second, m => m is PlayerStateMessage);

        var state = messages.OfType<PlayerStateMessage>().First();
        Assert.Contains(state.Inventory, s => s?.ItemId == "log_pine");
        Assert.True(state.SkillXp["woodcutting"] >= 20);
        Assert.Contains("tool_hatchet_field", state.Tools);
    }

    [Fact]
    public void Connect_Twice_Throws()
    {
        using var connection = Connect();

        Assert.Throws<InvalidOperationException>(connection.Connect);
    }

    private LocalGameConnection NewConnection() =>
        new(new SqliteSaveRepository(_savePath), new ConsoleGameLogger(), RepositoryPaths.Data, FastSettings, random: new Random(1));

    private IGameConnection Connect()
    {
        var connection = NewConnection();
        connection.Connect();
        return connection;
    }

    private static async Task<List<ServerMessage>> CollectUntilAsync(IGameConnection connection, Func<ServerMessage, bool> done)
    {
        var collected = new List<ServerMessage>();
        var deadline = DateTime.UtcNow + WaitTimeout;
        while (DateTime.UtcNow < deadline)
        {
            connection.ReceiveMessages(collected);
            if (collected.Any(done))
                return collected;
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }

        throw new TimeoutException($"Expected message not received. Got: {string.Join(", ", collected)}");
    }
}
