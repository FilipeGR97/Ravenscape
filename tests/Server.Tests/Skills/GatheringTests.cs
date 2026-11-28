using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Skills;

public sealed class GatheringTests
{
    private static readonly string[] Field =
    {
        "..........",
        "..........",
        "..........",
        "..........",
        "..........",
        "..........",
    };

    private static readonly TilePosition Pine = new(4, 1);
    private static readonly TilePosition SecondPine = new(8, 4);

    [Fact]
    public void OneClick_WalksToTheTree_CutsLogs_AndGainsXp()
    {
        var simulation = New(new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new GatherCommand(Pine));

        var messages = Run(simulation, 200);

        int logs = simulation.World.Character.Inventory.Count("log_pine");
        Assert.True(logs > 0, "No logs after 200 ticks.");
        Assert.Equal(logs * 20, simulation.World.Character.Skills.XpOf("woodcutting"));
        Assert.Contains(messages, m => m is GameTextMessage { Key: "woodcutting_start" });
        Assert.Contains(messages, m => m is XpGainedMessage { SkillId: "woodcutting", Amount: 20 });
    }

    [Fact]
    public void WhileCutting_SnapshotShowsActivityAndFacing()
    {
        var simulation = New(new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new GatherCommand(Pine));

        // Walking first (idle), then working as soon as the player arrives.
        EntitySnapshot? working = null;
        for (int tick = 0; tick < 5 && working is null; tick++)
        {
            var state = simulation.ProcessTick().OfType<WorldStateMessage>().Single();
            var player = state.Entities.Single(e => e.Kind == EntityKind.Player);
            if (player.Activity != EntityActivity.Idle)
                working = player;
        }

        Assert.NotNull(working);
        Assert.Equal(EntityActivity.Woodcutting, working.Activity);
        Assert.Equal(Pine, working.FacingTile);
    }

    [Fact]
    public void TreeRunsOut_PlayerStops_AndOnlyContinuesOnTheNextClick()
    {
        // Owner's decision: one click works one tree; when it falls the player stops.
        var simulation = New(new MapObjectPlacement("tree_pine", Pine), new MapObjectPlacement("tree_pine", SecondPine));
        simulation.Enqueue(new GatherCommand(Pine));
        var first = simulation.World.Objects.NodeAt(Pine)!;
        for (int tick = 0; tick < 2000 && !first.IsDepleted; tick++)
            simulation.ProcessTick();
        Assert.True(first.IsDepleted, "The pine never fell.");
        Assert.Null(simulation.World.Character.Action);
        int logs = simulation.World.Character.Inventory.Count("log_pine");
        var standing = simulation.World.Player.Position;

        TestWorlds.RunTicks(simulation, 100);

        Assert.Equal(standing, simulation.World.Player.Position);
        Assert.Equal(logs, simulation.World.Character.Inventory.Count("log_pine"));

        simulation.Enqueue(new GatherCommand(SecondPine));
        TestWorlds.RunTicks(simulation, 300);
        Assert.True(simulation.World.Character.Inventory.Count("log_pine") > logs, "The next click did not work the second tree.");
    }

    [Fact]
    public void ClickingAStump_IsNothingToGather()
    {
        var simulation = New(new MapObjectPlacement("tree_pine", Pine));
        simulation.World.Objects.NodeAt(Pine)!.Deplete(simulation.CurrentTick);
        simulation.Enqueue(new GatherCommand(Pine));

        Assert.Contains(new ActionRejectedMessage(ActionRejection.NothingToGather), simulation.ProcessTick());
        Assert.Null(simulation.World.Character.Action);
    }

    [Fact]
    public void TreeBlocksMovement()
    {
        var simulation = New(new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new MoveToCommand(Pine));

        TestWorlds.RunTicks(simulation, 10);

        Assert.NotEqual(Pine, simulation.World.Player.Position);
        Assert.Equal(1, simulation.World.Player.Position.ChebyshevDistanceTo(Pine));
    }

    [Fact]
    public void LevelTooLow_TellsThePlayerAndDoesNothing()
    {
        var simulation = New(new MapObjectPlacement("tree_ash", Pine));
        simulation.Enqueue(new GatherCommand(Pine));

        var messages = simulation.ProcessTick();

        var text = messages.OfType<GameTextMessage>().Single();
        Assert.Equal(GameTextKeys.LevelTooLow, text.Key);
        Assert.Equal("15", text.Args["level"]);
        Assert.Equal("Lenharia", text.Args["skill"]);
        Assert.Null(simulation.World.Character.Action);
    }

    [Fact]
    public void WithoutAHatchet_TellsWhichToolIsMissing()
    {
        var save = TestSaves.Character(new TilePosition(1, 1), tools: new[] { "tool_pickaxe_field" });
        var simulation = New(save, new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new GatherCommand(Pine));

        var text = simulation.ProcessTick().OfType<GameTextMessage>().Single();

        Assert.Equal(GameTextKeys.MissingTool, text.Key);
        Assert.Equal("Machadinha de campo", text.Args["tool"]);
    }

    [Fact]
    public void InventoryFills_GatheringStops()
    {
        var save = TestSaves.Character(new TilePosition(1, 1), inventory: TestSaves.Repeat("ore_tin", 26));
        var simulation = New(save, new MapObjectPlacement("tree_pine", Pine));
        var tree = simulation.World.Objects.NodeAt(Pine)!;
        var messages = new List<ServerMessage>();

        // Click again whenever the tree falls (and has grown back), like a player would.
        for (int tick = 0; tick < 3000 && !simulation.World.Character.Inventory.IsFull; tick++)
        {
            if (simulation.World.Character.Action is null && !tree.IsDepleted)
                simulation.Enqueue(new GatherCommand(Pine));
            messages.AddRange(simulation.ProcessTick());
        }

        Assert.True(simulation.World.Character.Inventory.IsFull);
        Assert.Equal(2, simulation.World.Character.Inventory.Count("log_pine"));
        Assert.Null(simulation.World.Character.Action);
        Assert.Contains(messages, m => m is GameTextMessage { Key: GameTextKeys.InventoryFull });
    }

    [Fact]
    public void ClickFlood_OnlyTheLastGatherCounts()
    {
        var other = new TilePosition(8, 4);
        var simulation = New(new MapObjectPlacement("tree_pine", Pine), new MapObjectPlacement("rock_copper", other));
        for (int i = 0; i < 40; i++)
            simulation.Enqueue(new GatherCommand(Pine));
        simulation.Enqueue(new GatherCommand(other));

        simulation.ProcessTick();

        var action = Assert.IsType<Ravenscape.Server.Skills.GatherAction>(simulation.World.Character.Action);
        Assert.Equal(other, action.Target.Position);
    }

    [Fact]
    public void FullInventory_CannotStart()
    {
        var save = TestSaves.Character(new TilePosition(1, 1), inventory: TestSaves.Repeat("ore_tin", 28));
        var simulation = New(save, new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new GatherCommand(Pine));

        var text = simulation.ProcessTick().OfType<GameTextMessage>().Single();

        Assert.Equal(GameTextKeys.InventoryFull, text.Key);
        Assert.Null(simulation.World.Character.Action);
    }

    [Fact]
    public void ClickingElsewhere_StopsGathering()
    {
        var simulation = New(new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new GatherCommand(Pine));
        TestWorlds.RunTicks(simulation, 10);

        simulation.Enqueue(new MoveToCommand(new TilePosition(1, 5)));
        TestWorlds.RunTicks(simulation, 10);
        int logs = simulation.World.Character.Inventory.Count("log_pine");
        TestWorlds.RunTicks(simulation, 50);

        Assert.Null(simulation.World.Character.Action);
        Assert.Equal(logs, simulation.World.Character.Inventory.Count("log_pine"));
    }

    [Fact]
    public void ClickingEmptyGround_IsNothingToGather()
    {
        var simulation = New(new MapObjectPlacement("tree_pine", Pine));
        simulation.Enqueue(new GatherCommand(new TilePosition(2, 2)));

        Assert.Contains(new ActionRejectedMessage(ActionRejection.NothingToGather), simulation.ProcessTick());
    }

    [Fact]
    public void Mining_OneOrePerClick_RockRespawns()
    {
        var rock = new TilePosition(4, 1);
        var simulation = New(new MapObjectPlacement("rock_copper", rock));
        var node = simulation.World.Objects.NodeAt(rock)!;
        simulation.Enqueue(new GatherCommand(rock));
        for (int tick = 0; tick < 500 && !node.IsDepleted; tick++)
            simulation.ProcessTick();

        Assert.Equal(1, simulation.World.Character.Inventory.Count("ore_copper"));
        Assert.Null(simulation.World.Character.Action);

        for (int tick = 0; tick < 50 && node.IsDepleted; tick++)
            simulation.ProcessTick();
        Assert.False(node.IsDepleted, "The rock did not respawn.");
        simulation.Enqueue(new GatherCommand(rock));
        for (int tick = 0; tick < 500 && !node.IsDepleted; tick++)
            simulation.ProcessTick();

        Assert.Equal(2, simulation.World.Character.Inventory.Count("ore_copper"));
        Assert.Equal(36, simulation.World.Character.Skills.XpOf("mining"));
    }

    private static GameSimulation New(params MapObjectPlacement[] objects) =>
        New(TestSaves.Character(new TilePosition(1, 1)), objects);

    private static GameSimulation New(InMemorySaveRepository save, params MapObjectPlacement[] objects) =>
        TestWorlds.Simulation(TestWorlds.MapWithObjects(Field, new TilePosition(1, 1), objects), save);

    private static List<ServerMessage> Run(GameSimulation simulation, int ticks)
    {
        var all = new List<ServerMessage>();
        for (int i = 0; i < ticks; i++)
            all.AddRange(simulation.ProcessTick());
        return all;
    }
}
