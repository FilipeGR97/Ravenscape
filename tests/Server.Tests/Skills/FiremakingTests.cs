using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Skills;

public sealed class FiremakingTests
{
    private static readonly string[] Field =
    {
        "..........",
        "..........",
        "....D.....",
        "..........",
    };

    private static readonly TilePosition Start = new(6, 1);

    [Fact]
    public void OneClick_LightsEveryLogOfThatKind_SteppingWestEachTime()
    {
        var simulation = New(TestSaves.Repeat("log_pine", 3));
        simulation.Enqueue(new LightFireCommand(0));

        // Stop as soon as the action ends: fires only last 60 ticks.
        var messages = new List<ServerMessage>();
        for (int tick = 0; tick < 200 && (tick == 0 || simulation.World.Character.Action is not null); tick++)
            messages.AddRange(simulation.ProcessTick());

        var fires = simulation.World.Objects.Fires.Select(f => f.Position).ToList();
        Assert.Equal(new[] { new TilePosition(6, 1), new TilePosition(5, 1), new TilePosition(4, 1) }, fires.OrderByDescending(p => p.X));
        Assert.Equal(0, simulation.World.Character.Inventory.Count("log_pine"));
        Assert.Equal(90, simulation.World.Character.Skills.XpOf("survival"));
        Assert.Equal(3, messages.Count(m => m is GameTextMessage { Key: GameTextKeys.FireLit }));
        Assert.Null(simulation.World.Character.Action);
    }

    [Fact]
    public void Fire_BlocksItsTile_AndBurnsOut()
    {
        var simulation = New(new[] { "log_pine" });
        simulation.Enqueue(new LightFireCommand(0));
        while (!simulation.World.Objects.Fires.Any())
            simulation.ProcessTick();

        Assert.False(simulation.World.Collision.IsWalkable(Start));
        TestWorlds.RunTicks(simulation, 61);

        Assert.Empty(simulation.World.Objects.Fires);
        Assert.True(simulation.World.Collision.IsWalkable(Start));
    }

    [Fact]
    public void CannotLightInADoorway()
    {
        var save = TestSaves.Character(new TilePosition(4, 2), inventory: new[] { "log_pine" });
        var map = TestWorlds.MapWithObjects(Field, new TilePosition(4, 3));
        var simulation = TestWorlds.Simulation(map, save);
        simulation.World.Doors.SetOpen(new TilePosition(4, 2), true);
        // The saved position is a door tile, so the player loads beside it; walk back into the open doorway.
        simulation.Enqueue(new MoveToCommand(new TilePosition(4, 2)));
        TestWorlds.RunTicks(simulation, 3);

        simulation.Enqueue(new LightFireCommand(0));
        var text = simulation.ProcessTick().OfType<GameTextMessage>().Single();

        Assert.Equal(GameTextKeys.CannotLightHere, text.Key);
        Assert.Empty(simulation.World.Objects.Fires);
    }

    [Fact]
    public void WithoutFlint_TellsWhatIsMissing()
    {
        var simulation = New(new[] { "log_pine" }, tools: new[] { "tool_hatchet_field" });
        simulation.Enqueue(new LightFireCommand(0));

        var text = simulation.ProcessTick().OfType<GameTextMessage>().Single();

        Assert.Equal(GameTextKeys.MissingTool, text.Key);
        Assert.Equal("Pederneira", text.Args["tool"]);
    }

    [Fact]
    public void LogNeedsHigherLevel_IsRefused()
    {
        var simulation = New(new[] { "log_ash" });
        simulation.Enqueue(new LightFireCommand(0));

        var text = simulation.ProcessTick().OfType<GameTextMessage>().Single();

        Assert.Equal(GameTextKeys.LevelTooLow, text.Key);
        Assert.Equal("Sobrevivência", text.Args["skill"]);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(-1)]
    [InlineData(99)]
    public void SlotWithoutALog_IsInvalidItem(int slot)
    {
        var simulation = New(new[] { "log_pine", "ore_tin" });
        simulation.Enqueue(new LightFireCommand(slot == 5 ? 1 : slot));

        Assert.Contains(new ActionRejectedMessage(ActionRejection.InvalidItem), simulation.ProcessTick());
    }

    private static GameSimulation New(string[] inventory, string[]? tools = null)
    {
        var save = TestSaves.Character(Start, inventory: inventory, tools: tools);
        return TestWorlds.Simulation(TestWorlds.MapWithObjects(Field, Start), save);
    }

    private static List<ServerMessage> Run(GameSimulation simulation, int ticks)
    {
        var all = new List<ServerMessage>();
        for (int i = 0; i < ticks; i++)
            all.AddRange(simulation.ProcessTick());
        return all;
    }
}
