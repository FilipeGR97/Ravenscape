using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Inventory;

public sealed class DropItemTests
{
    [Fact]
    public void Drop_RemovesTheItemAndTellsThePlayer()
    {
        var simulation = New("ore_tin", "log_pine");
        simulation.Enqueue(new DropItemCommand(0));

        var messages = simulation.ProcessTick();

        Assert.Null(simulation.World.Character.Inventory.At(0));
        Assert.Equal(1, simulation.World.Character.Inventory.Count("log_pine"));
        var text = messages.OfType<GameTextMessage>().Single();
        Assert.Equal(GameTextKeys.ItemDropped, text.Key);
        Assert.Equal("Estanho", text.Args["item"]);
        Assert.Contains(messages, m => m is PlayerStateMessage);
    }

    [Fact]
    public void SeveralDropsInOneTick_AllCount()
    {
        var simulation = New("ore_tin", "ore_tin", "ore_tin");
        simulation.Enqueue(new DropItemCommand(0));
        simulation.Enqueue(new DropItemCommand(1));
        simulation.Enqueue(new DropItemCommand(2));

        simulation.ProcessTick();

        Assert.Equal(28, simulation.World.Character.Inventory.FreeSlots);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(-1)]
    [InlineData(28)]
    public void DropEmptyOrInvalidSlot_IsRejected(int slot)
    {
        var simulation = New("ore_tin");
        simulation.Enqueue(new DropItemCommand(slot));

        Assert.Contains(new ActionRejectedMessage(ActionRejection.InvalidItem), simulation.ProcessTick());
        Assert.Equal(1, simulation.World.Character.Inventory.Count("ore_tin"));
    }

    [Fact]
    public void DroppingTheSameSlotTwice_RemovesOnlyOnce()
    {
        // Guards against duplicate commands double-processing a stack.
        var simulation = New("ore_tin", "ore_copper");
        simulation.Enqueue(new DropItemCommand(0));
        simulation.Enqueue(new DropItemCommand(0));

        var messages = simulation.ProcessTick();

        Assert.Equal(1, simulation.World.Character.Inventory.Count("ore_copper"));
        Assert.Contains(new ActionRejectedMessage(ActionRejection.InvalidItem), messages);
    }

    [Fact]
    public void Dropping_DoesNotInterruptGathering()
    {
        var pine = new TilePosition(3, 1);
        var map = TestWorlds.MapWithObjects(new[] { ".....", ".....", "....." }, new TilePosition(1, 1), new MapObjectPlacement("tree_pine", pine));
        var simulation = TestWorlds.Simulation(map, TestSaves.Character(new TilePosition(1, 1), inventory: new[] { "ore_tin" }));
        simulation.Enqueue(new GatherCommand(pine));
        TestWorlds.RunTicks(simulation, 3);

        simulation.Enqueue(new DropItemCommand(0));
        simulation.ProcessTick();

        Assert.NotNull(simulation.World.Character.Action);
    }

    private static GameSimulation New(params string[] inventory) =>
        TestWorlds.Simulation(TestWorlds.OpenField(), TestSaves.Character(new TilePosition(1, 1), inventory: inventory));
}
