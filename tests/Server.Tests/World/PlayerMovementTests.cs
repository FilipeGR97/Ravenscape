using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.World;

public sealed class PlayerMovementTests
{
    [Fact]
    public void MoveTo_WalksOneTilePerTick()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());
        simulation.Enqueue(new MoveToCommand(new(5, 1)));

        simulation.ProcessTick();
        Assert.Equal(new TilePosition(2, 1), Player(simulation));

        TestWorlds.RunTicks(simulation, 3);
        Assert.Equal(new TilePosition(5, 1), Player(simulation));

        TestWorlds.RunTicks(simulation, 5);
        Assert.Equal(new TilePosition(5, 1), Player(simulation));
    }

    [Fact]
    public void MoveTo_AroundWall_NeverStandsOnWallAndArrives()
    {
        var map = TestWorlds.Map(
            new[]
            {
                "..........",
                "....#.....",
                "....#.....",
                "....#.....",
                "..........",
            },
            new TilePosition(1, 2));
        var simulation = TestWorlds.Simulation(map);
        simulation.Enqueue(new MoveToCommand(new(8, 2)));

        var previous = Player(simulation);
        for (int tick = 0; tick < 20; tick++)
        {
            simulation.ProcessTick();
            var now = Player(simulation);
            Assert.True(map.Collision.IsWalkable(now), $"Player on wall at {now}");
            Assert.True(previous.ChebyshevDistanceTo(now) <= 1, $"Jumped from {previous} to {now}");
            previous = now;
        }

        Assert.Equal(new TilePosition(8, 2), Player(simulation));
    }

    [Fact]
    public void MoveTo_WallTile_StopsBesideIt()
    {
        var map = TestWorlds.Map(new[] { "......", "....#.", "......" }, new TilePosition(0, 1));
        var simulation = TestWorlds.Simulation(map);
        simulation.Enqueue(new MoveToCommand(new(4, 1)));

        TestWorlds.RunTicks(simulation, 10);

        Assert.Equal(1, Player(simulation).ChebyshevDistanceTo(new(4, 1)));
    }

    [Fact]
    public void MoveTo_TooFar_IsRejectedAndPlayerStays()
    {
        var map = TestWorlds.Map(new[] { new string('.', 60) }, new TilePosition(0, 0));
        var simulation = TestWorlds.Simulation(map);
        simulation.Enqueue(new MoveToCommand(new(55, 0)));

        var messages = simulation.ProcessTick();

        Assert.Contains(new ActionRejectedMessage(ActionRejection.TooFar), messages);
        Assert.Equal(new TilePosition(0, 0), Player(simulation));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 99)]
    [InlineData(int.MinValue, 0)]
    [InlineData(int.MaxValue, int.MinValue)]
    public void MoveTo_OutsideMap_IsRejected(int x, int z)
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());
        simulation.Enqueue(new MoveToCommand(new(x, z)));

        var messages = simulation.ProcessTick();

        Assert.Contains(new ActionRejectedMessage(ActionRejection.TooFar), messages);
        Assert.False(simulation.World.Player.HasPath);
    }

    [Fact]
    public void MoveTo_PastClosedDoor_NeverPassesThrough()
    {
        var map = TestWorlds.Map(new[] { "#####", "..D..", "#####" }, new TilePosition(0, 1));
        var simulation = TestWorlds.Simulation(map);
        simulation.Enqueue(new MoveToCommand(new(4, 1)));

        for (int tick = 0; tick < 10; tick++)
        {
            simulation.ProcessTick();
            Assert.True(Player(simulation).X < 2, $"Player passed the closed door: {Player(simulation)}");
        }

        Assert.Equal(new TilePosition(1, 1), Player(simulation));
    }

    [Fact]
    public void MoveTo_FromEnclosedTile_IsRejectedAsUnreachable()
    {
        var map = TestWorlds.Map(new[] { "#####", "#.#..", "#####" }, new TilePosition(1, 1));
        var simulation = TestWorlds.Simulation(map);
        simulation.Enqueue(new MoveToCommand(new(3, 1)));

        var messages = simulation.ProcessTick();

        Assert.Contains(new ActionRejectedMessage(ActionRejection.Unreachable), messages);
    }

    [Fact]
    public void SeveralClicksInOneTick_LastOneWins()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());
        simulation.Enqueue(new MoveToCommand(new(8, 1)));
        simulation.Enqueue(new MoveToCommand(new(1, 5)));

        TestWorlds.RunTicks(simulation, 10);

        Assert.Equal(new TilePosition(1, 5), Player(simulation));
    }

    [Fact]
    public void ClickFlood_TheNewestClickSurvives()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());
        for (int i = 0; i < TestWorlds.Settings.MaxCommandsPerTick + 20; i++)
            simulation.Enqueue(new MoveToCommand(new(8, 1)));
        simulation.Enqueue(new MoveToCommand(new(1, 7)));

        TestWorlds.RunTicks(simulation, 10);

        Assert.Equal(new TilePosition(1, 7), Player(simulation));
    }

    [Fact]
    public void NewClick_ReplacesWalkInProgress()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());
        simulation.Enqueue(new MoveToCommand(new(8, 1)));
        TestWorlds.RunTicks(simulation, 2);

        simulation.Enqueue(new MoveToCommand(new(3, 6)));
        TestWorlds.RunTicks(simulation, 10);

        Assert.Equal(new TilePosition(3, 6), Player(simulation));
    }

    [Fact]
    public void WorldState_ReportsPlayerPositionEveryTick()
    {
        var simulation = TestWorlds.Simulation(TestWorlds.OpenField());
        simulation.Enqueue(new MoveToCommand(new(3, 1)));

        var state = simulation.ProcessTick().OfType<WorldStateMessage>().Single();

        var player = Assert.Single(state.Entities, e => e.Kind == EntityKind.Player);
        Assert.Equal(new TilePosition(2, 1), player.Position);
    }

    private static TilePosition Player(GameSimulation simulation) => simulation.World.Player.Position;
}
