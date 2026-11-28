using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.World;

public sealed class DoorTests
{
    private static readonly TilePosition Door = new(3, 1);

    private static readonly string[] Corridor =
    {
        "#######",
        "...D...",
        "#######",
    };

    [Fact]
    public void Interact_WalksBesideDoorThenOpensIt()
    {
        var simulation = NewSimulation();
        simulation.Enqueue(new InteractDoorCommand(Door));

        TestWorlds.RunTicks(simulation, 5);

        Assert.True(simulation.World.Doors.IsOpen(Door));
        Assert.Equal(new TilePosition(2, 1), simulation.World.Player.Position);
    }

    [Fact]
    public void LastStepAndDoorToggle_HappenInTheSameTick()
    {
        // Pins the phase order: DoorSystem must run after MovementSystem within a tick.
        var simulation = TestWorlds.Simulation(TestWorlds.Map(Corridor, new TilePosition(1, 1)));
        simulation.Enqueue(new InteractDoorCommand(Door));

        simulation.ProcessTick();

        Assert.Equal(new TilePosition(2, 1), simulation.World.Player.Position);
        Assert.True(simulation.World.Doors.IsOpen(Door));
    }

    [Fact]
    public void OpenDoor_CanBeWalkedThrough_AndAppearsInSnapshot()
    {
        var simulation = NewSimulation();
        simulation.Enqueue(new InteractDoorCommand(Door));
        TestWorlds.RunTicks(simulation, 5);

        simulation.Enqueue(new MoveToCommand(new(6, 1)));
        TestWorlds.RunTicks(simulation, 5);
        var state = simulation.ProcessTick().OfType<WorldStateMessage>().Single();

        Assert.Equal(new TilePosition(6, 1), simulation.World.Player.Position);
        Assert.Equal(new[] { Door }, state.OpenDoors);
    }

    [Fact]
    public void Interact_Again_ClosesDoor()
    {
        var simulation = NewSimulation();
        simulation.Enqueue(new InteractDoorCommand(Door));
        TestWorlds.RunTicks(simulation, 5);

        simulation.Enqueue(new InteractDoorCommand(Door));
        TestWorlds.RunTicks(simulation, 2);

        Assert.False(simulation.World.Doors.IsOpen(Door));
    }

    [Fact]
    public void Close_WithSomeoneInDoorway_IsRejectedAndDoorStaysOpen()
    {
        var simulation = NewSimulation();
        simulation.Enqueue(new InteractDoorCommand(Door));
        TestWorlds.RunTicks(simulation, 5);
        simulation.World.AddEntity(EntityKind.Bot, "Bloqueio", Door);

        simulation.Enqueue(new InteractDoorCommand(Door));
        var messages = simulation.ProcessTick();

        Assert.Contains(new ActionRejectedMessage(ActionRejection.DoorwayOccupied), messages);
        Assert.True(simulation.World.Doors.IsOpen(Door));
    }

    [Fact]
    public void Interact_WithFloorTile_IsRejected()
    {
        var simulation = NewSimulation();
        simulation.Enqueue(new InteractDoorCommand(new(1, 1)));

        var messages = simulation.ProcessTick();

        Assert.Contains(new ActionRejectedMessage(ActionRejection.NotADoor), messages);
    }

    [Fact]
    public void DoorClosingAhead_StopsWalkerBeforeIt()
    {
        // A path planned through an open door must be re-checked every step.
        var simulation = NewSimulation();
        var world = simulation.World;
        world.Doors.SetOpen(Door, true);
        var walker = world.AddEntity(EntityKind.Bot, "Andarilho", new TilePosition(1, 1));
        walker.SetPath(new TilePosition[] { new(2, 1), new(3, 1), new(4, 1) });

        simulation.ProcessTick();
        world.Doors.SetOpen(Door, false);
        TestWorlds.RunTicks(simulation, 3);

        Assert.Equal(new TilePosition(2, 1), walker.Position);
        Assert.False(walker.HasPath);
    }

    [Fact]
    public void NewClickWhileWalkingToDoor_CancelsTheDoorAction()
    {
        var simulation = NewSimulation();
        simulation.Enqueue(new InteractDoorCommand(Door));
        simulation.ProcessTick();

        simulation.Enqueue(new MoveToCommand(new(0, 1)));
        TestWorlds.RunTicks(simulation, 5);

        Assert.False(simulation.World.Doors.IsOpen(Door));
    }

    private static GameSimulation NewSimulation() =>
        TestWorlds.Simulation(TestWorlds.Map(Corridor, new TilePosition(0, 1)));
}
