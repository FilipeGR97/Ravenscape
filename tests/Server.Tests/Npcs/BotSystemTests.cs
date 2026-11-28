using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Npcs;

public sealed class BotSystemTests
{
    private static readonly WorldMap RealMap =
        WorldMapLoader.Load(WorldPaths.MapFile(RepositoryPaths.Data, "campo_de_testes"));

    [Fact]
    public void Bots_AreSpawnedFromMapData()
    {
        var simulation = TestWorlds.Simulation(RealMap);

        var bots = Bots(simulation);

        Assert.Equal(RealMap.Bots.Select(b => b.Name), bots.Select(b => b.Name));
        Assert.Equal(RealMap.Bots.Select(b => b.Position), bots.Select(b => b.Position));
    }

    [Fact]
    public void Bots_OverManyTicks_OnlyTakeLegalSteps()
    {
        var simulation = TestWorlds.Simulation(RealMap, seed: 42);
        var collision = simulation.World.Collision;
        var previous = Bots(simulation).ToDictionary(b => b.Id, b => b.Position);

        for (int tick = 0; tick < 3000; tick++)
        {
            simulation.ProcessTick();
            foreach (var bot in Bots(simulation))
            {
                Assert.True(collision.IsWalkable(bot.Position), $"Tick {tick}: {bot.Name} on blocked tile {bot.Position}");
                Assert.True(previous[bot.Id].ChebyshevDistanceTo(bot.Position) <= 1, $"Tick {tick}: {bot.Name} jumped");
                previous[bot.Id] = bot.Position;
            }
        }
    }

    [Fact]
    public void Bots_NeverCrossTheWallWhileDoorsAreClosed()
    {
        // Tomé spawns south of the long wall (row 40); both its doors stay closed in this test.
        var simulation = TestWorlds.Simulation(RealMap, seed: 7);
        var tome = Bots(simulation).Single(b => b.Name == "Tomé");

        for (int tick = 0; tick < 2000; tick++)
        {
            simulation.ProcessTick();
            Assert.True(tome.Position.Z > 40, $"Tick {tick}: Tomé crossed the wall at {tome.Position}");
        }
    }

    [Fact]
    public void Bots_ActuallyWander()
    {
        var simulation = TestWorlds.Simulation(RealMap, seed: 3);

        TestWorlds.RunTicks(simulation, 200);

        Assert.Contains(Bots(simulation), bot => bot.Position != RealMap.Bots.Single(s => s.Name == bot.Name).Position);
    }

    [Fact]
    public void SameSeed_GivesSameBotPositions()
    {
        var first = TestWorlds.Simulation(RealMap, seed: 11);
        var second = TestWorlds.Simulation(RealMap, seed: 11);

        TestWorlds.RunTicks(first, 300);
        TestWorlds.RunTicks(second, 300);

        Assert.Equal(Bots(first).Select(b => b.Position), Bots(second).Select(b => b.Position));
    }

    private static IEnumerable<Server.World.WorldEntity> Bots(GameSimulation simulation) =>
        simulation.World.Entities.Where(e => e.Kind == EntityKind.Bot);
}
