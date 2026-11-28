using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.World;

public sealed class RunningTests
{
    private static TilePosition Player(GameSimulation simulation) => simulation.World.Player.Position;

    private static GameSimulation Field() => TestWorlds.Simulation(TestWorlds.OpenField(20));

    [Fact]
    public void Running_MovesTwoTilesPerTick()
    {
        var simulation = Field();
        simulation.Enqueue(new SetRunCommand(true));
        simulation.Enqueue(new MoveToCommand(new(9, 1)));

        simulation.ProcessTick();
        Assert.Equal(new TilePosition(3, 1), Player(simulation));

        TestWorlds.RunTicks(simulation, 3);
        Assert.Equal(new TilePosition(9, 1), Player(simulation));
    }

    [Fact]
    public void Running_TellsTheClientTheTileInBetween()
    {
        var simulation = Field();
        simulation.Enqueue(new SetRunCommand(true));
        simulation.Enqueue(new MoveToCommand(new(9, 1)));

        var state = simulation.ProcessTick().OfType<WorldStateMessage>().Single();

        var player = state.Entities.Single(e => e.EntityId == simulation.World.Player.Id);
        Assert.Equal(new TilePosition(3, 1), player.Position);
        Assert.Equal(new TilePosition(2, 1), player.RunVia);
    }

    [Fact]
    public void Walking_HasNoTileInBetween()
    {
        var simulation = Field();
        simulation.Enqueue(new MoveToCommand(new(9, 1)));

        var state = simulation.ProcessTick().OfType<WorldStateMessage>().Single();

        Assert.Null(state.Entities.Single(e => e.EntityId == simulation.World.Player.Id).RunVia);
    }

    [Fact]
    public void Running_OneTileLeft_TakesAndPaysOnlyThatTile()
    {
        var simulation = Field();
        var settings = simulation.World.Content.RunEnergy;
        simulation.Enqueue(new SetRunCommand(true));
        simulation.Enqueue(new MoveToCommand(new(2, 1)));

        simulation.ProcessTick();

        Assert.Equal(new TilePosition(2, 1), Player(simulation));
        Assert.Equal(settings.MaxEnergy - settings.DrainPerTile, simulation.World.Character.Run.Energy);
    }

    [Fact]
    public void Running_SpendsEnergy_AndWalkingRecoversIt()
    {
        var simulation = Field();
        var settings = simulation.World.Content.RunEnergy;
        simulation.Enqueue(new SetRunCommand(true));
        simulation.Enqueue(new MoveToCommand(new(9, 1)));
        TestWorlds.RunTicks(simulation, 4);
        int afterRun = simulation.World.Character.Run.Energy;
        Assert.Equal(settings.MaxEnergy - (8 * settings.DrainPerTile), afterRun);

        simulation.Enqueue(new SetRunCommand(false));
        simulation.Enqueue(new MoveToCommand(new(9, 5)));
        simulation.ProcessTick();
        Assert.Equal(afterRun + settings.RegenPerTickMoving, simulation.World.Character.Run.Energy);
    }

    [Fact]
    public void StandingStill_RecoversFasterThanWalking()
    {
        var simulation = Field();
        var settings = simulation.World.Content.RunEnergy;
        simulation.World.Character.Run.Restore(5000, running: false);

        simulation.ProcessTick();

        Assert.Equal(5000 + settings.RegenPerTickResting, simulation.World.Character.Run.Energy);
    }

    [Fact]
    public void RunningOutOfEnergy_SwitchesToWalking_AndTellsThePlayer()
    {
        var simulation = Field();
        var run = simulation.World.Character.Run;
        // Just enough to start; two ticks of running empty it.
        run.Restore(simulation.World.Content.RunEnergy.MinEnergyToStart, running: true);
        simulation.Enqueue(new MoveToCommand(new(19, 1)));

        var messages = new List<ServerMessage>();
        for (int tick = 0; tick < 3 && run.IsRunning; tick++)
            messages.AddRange(simulation.ProcessTick());

        Assert.False(run.IsRunning);
        Assert.Equal(0, run.Energy);
        Assert.Single(messages, m => m is GameTextMessage { Key: GameTextKeys.RunEnergyDepleted });
        Assert.Contains(new RunEnergyMessage(0, false), messages);

        // The walk goes on, one tile per tick.
        var before = Player(simulation);
        simulation.ProcessTick();
        Assert.Equal(1, before.ChebyshevDistanceTo(Player(simulation)));
    }

    [Fact]
    public void StartingToRun_WithoutEnergy_IsRejected()
    {
        var simulation = Field();
        simulation.World.Character.Run.Restore(0, running: false);
        simulation.Enqueue(new SetRunCommand(true));

        var messages = simulation.ProcessTick();

        Assert.Contains(new ActionRejectedMessage(ActionRejection.NotEnoughRunEnergy), messages);
        Assert.False(simulation.World.Character.Run.IsRunning);
    }

    [Fact]
    public void TogglingRun_DoesNotStopTheWalk()
    {
        var simulation = Field();
        simulation.Enqueue(new MoveToCommand(new(9, 1)));
        simulation.ProcessTick();

        simulation.Enqueue(new SetRunCommand(true));
        simulation.ProcessTick();

        Assert.Equal(new TilePosition(4, 1), Player(simulation));
    }

    [Fact]
    public void RunOrb_IsSentAtStart_AndOnlyWhenItWouldLookDifferent()
    {
        var simulation = Field();

        var first = simulation.ProcessTick();
        var second = simulation.ProcessTick();

        Assert.Contains(new RunEnergyMessage(100, false), first);
        Assert.DoesNotContain(second, m => m is RunEnergyMessage);

        simulation.Enqueue(new SetRunCommand(true));
        Assert.Contains(new RunEnergyMessage(100, true), simulation.ProcessTick());
    }

    [Fact]
    public void Bots_NeverRun()
    {
        var map = TestWorlds.Map(
            Enumerable.Repeat(new string('.', 20), 20).ToArray(),
            new TilePosition(1, 1),
            new BotSpawn("bot_a", "A", new TilePosition(10, 10), WanderRadius: 6, MinIdleTicks: 1, MaxIdleTicks: 1));
        var simulation = TestWorlds.Simulation(map);
        simulation.Enqueue(new SetRunCommand(true));
        var bot = simulation.World.Entities[1];

        for (int tick = 0; tick < 40; tick++)
        {
            var before = bot.Position;
            simulation.ProcessTick();
            Assert.True(before.ChebyshevDistanceTo(bot.Position) <= 1, $"Bot moved {before} -> {bot.Position}");
        }
    }
}
