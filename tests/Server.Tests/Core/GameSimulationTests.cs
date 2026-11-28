using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Core;

public sealed class GameSimulationTests
{
    [Fact]
    public void LoadOrCreate_WithoutSave_StartsAtTickZeroOnSpawn()
    {
        var map = TestWorlds.OpenField();
        var simulation = TestWorlds.Simulation(map);

        Assert.Equal(0, simulation.CurrentTick);
        Assert.False(simulation.LoadedFromSave);
        Assert.Equal(map.PlayerSpawn, simulation.World.Player.Position);
        Assert.Equal(new GameLoadedMessage(0, false, "mapa_teste", simulation.World.Player.Id), simulation.CreateLoadedMessage());
    }

    [Fact]
    public void LoadOrCreate_WithSave_ResumesTickAndPosition()
    {
        var repository = new InMemorySaveRepository(new SaveData(250, DateTimeOffset.UnixEpoch, new TilePosition(5, 6)));

        var simulation = TestWorlds.Simulation(TestWorlds.OpenField(), repository);

        Assert.Equal(250, simulation.CurrentTick);
        Assert.True(simulation.LoadedFromSave);
        Assert.Equal(new TilePosition(5, 6), simulation.World.Player.Position);
    }

    [Fact]
    public void LoadOrCreate_SavedPositionNoLongerWalkable_UsesSpawnAndWarns()
    {
        var map = TestWorlds.Map(new[] { "....", ".#..", "...." }, new TilePosition(0, 0));
        var repository = new InMemorySaveRepository(new SaveData(10, DateTimeOffset.UnixEpoch, new TilePosition(1, 1)));
        var logger = new RecordingLogger();

        var simulation = TestWorlds.Simulation(map, repository, logger);

        Assert.Equal(new TilePosition(0, 0), simulation.World.Player.Position);
        Assert.Contains(logger.Warnings, w => w.Contains("not walkable"));
    }

    [Fact]
    public void LoadOrCreate_SavedInDoorway_StartsBesideTheDoor()
    {
        // Doors load closed, so a doorway save must not trap the player or send them to spawn.
        var map = TestWorlds.Map(new[] { "#####", "..D..", "#####" }, new TilePosition(0, 1));
        var repository = new InMemorySaveRepository(new SaveData(10, DateTimeOffset.UnixEpoch, new TilePosition(2, 1)));

        var simulation = TestWorlds.Simulation(map, repository);

        var start = simulation.World.Player.Position;
        Assert.True(start.IsCardinallyAdjacentTo(new TilePosition(2, 1)), $"Started at {start}");
        Assert.True(map.Collision.IsWalkable(start));
    }

    [Fact]
    public void LoadOrCreate_OldSaveWithoutPosition_UsesSpawn()
    {
        var map = TestWorlds.OpenField();
        var repository = new InMemorySaveRepository(new SaveData(10, DateTimeOffset.UnixEpoch));

        var simulation = TestWorlds.Simulation(map, repository);

        Assert.Equal(map.PlayerSpawn, simulation.World.Player.Position);
    }

    [Fact]
    public void LoadOrCreate_UnreadableSave_ThrowsInsteadOfStartingNewWorld()
    {
        // Regression guard: a fresh world would autosave over the player's real progress.
        var repository = new InMemorySaveRepository { FailLoads = true };

        Assert.Throws<PersistenceException>(() => TestWorlds.Simulation(TestWorlds.OpenField(), repository));
        Assert.Empty(repository.Saves);
    }

    [Fact]
    public void ProcessTick_AdvancesTickAndBroadcastsState()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());

        var messages = simulation.ProcessTick();

        Assert.Equal(1, simulation.CurrentTick);
        var state = Assert.IsType<WorldStateMessage>(messages[^1]);
        Assert.Equal(1, state.WorldTick);
        Assert.Contains(state.Entities, e => e.EntityId == simulation.World.Player.Id);
    }

    [Fact]
    public void ProcessTick_SaveRequest_SavesPositionBeforeStateOutput()
    {
        var repository = new InMemorySaveRepository();
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField(), repository);
        simulation.Enqueue(new RequestSaveCommand());

        var messages = simulation.ProcessTick();

        Assert.Equal(new SaveResultMessage(true, 1, null), messages[0]);
        Assert.IsType<WorldStateMessage>(messages[1]);
        Assert.Equal(simulation.World.Player.Position, Assert.Single(repository.Saves).PlayerPosition);
    }

    [Fact]
    public void ProcessTick_CommandsOnlyApplyToOneTick()
    {
        var repository = new InMemorySaveRepository();
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField(), repository);
        simulation.Enqueue(new RequestSaveCommand());

        simulation.ProcessTick();
        simulation.ProcessTick();

        Assert.Single(repository.Saves);
    }

    [Fact]
    public void ProcessTick_OverCommandLimit_DropsExtraAndWarns()
    {
        var logger = new RecordingLogger();
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField(), logger: logger);
        for (int i = 0; i < TestWorlds.Settings.MaxCommandsPerTick + 2; i++)
            simulation.Enqueue(new RequestSaveCommand());

        simulation.ProcessTick();

        Assert.Contains(logger.Warnings, w => w.Contains("dropped 2 commands"));
    }

    [Fact]
    public void Enqueue_Null_Throws()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());

        Assert.Throws<ArgumentNullException>(() => simulation.Enqueue(null!));
    }
}
