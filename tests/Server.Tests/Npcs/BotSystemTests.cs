using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Npcs;

public sealed class BotSystemTests
{
    // Own map, so editing data/world never breaks these tests. Row 6 is a wall with one
    // closed door; the bot spawns south of it with a radius that reaches the north side.
    private static readonly WorldMap DividedMap = TestWorlds.Map(
        new[]
        {
            "............",
            "............",
            "...##.......",
            "...##.......",
            "............",
            "............",
            "#####D######",
            "............",
            "......#.....",
            "......#.....",
            "............",
            "............",
        },
        new TilePosition(0, 0),
        new BotSpawn("bot_sul", "Sul", new TilePosition(5, 9), WanderRadius: 6, MinIdleTicks: 1, MaxIdleTicks: 3),
        new BotSpawn("bot_norte", "Norte", new TilePosition(8, 1), WanderRadius: 4, MinIdleTicks: 1, MaxIdleTicks: 3));

    [Fact]
    public void Bots_AreSpawnedFromMapData()
    {
        var simulation = TestWorlds.Simulation(DividedMap);

        var bots = Bots(simulation);

        Assert.Equal(new[] { "Sul", "Norte" }, bots.Select(b => b.Name));
        Assert.Equal(DividedMap.Bots.Select(b => b.Position), bots.Select(b => b.Position));
    }

    [Fact]
    public void Bots_OverManyTicks_OnlyTakeLegalSteps()
    {
        var simulation = TestWorlds.Simulation(DividedMap, seed: 42);
        var collision = simulation.World.Collision;
        var previous = Bots(simulation).ToDictionary(b => b.Id, b => b.Position);

        for (int tick = 0; tick < 3000; tick++)
        {
            simulation.ProcessTick();
            foreach (var bot in Bots(simulation))
            {
                var from = previous[bot.Id];
                Assert.True(collision.IsWalkable(bot.Position), $"Tick {tick}: {bot.Name} on blocked tile {bot.Position}");
                if (from != bot.Position)
                {
                    var direction = new Direction(bot.Position.X - from.X, bot.Position.Z - from.Z);
                    Assert.True(from.ChebyshevDistanceTo(bot.Position) == 1, $"Tick {tick}: {bot.Name} jumped");
                    Assert.True(Pathfinder.CanStep(collision, from, direction), $"Tick {tick}: {bot.Name} cut a corner");
                }

                previous[bot.Id] = bot.Position;
            }
        }
    }

    [Fact]
    public void Bots_NeverCrossAClosedDoor()
    {
        var simulation = TestWorlds.Simulation(DividedMap, seed: 7);
        var south = Bots(simulation).Single(b => b.Name == "Sul");

        for (int tick = 0; tick < 3000; tick++)
        {
            simulation.ProcessTick();
            Assert.True(south.Position.Z > 6, $"Tick {tick}: bot crossed the wall at {south.Position}");
        }
    }

    [Fact]
    public void Bots_ActuallyWander()
    {
        var simulation = TestWorlds.Simulation(DividedMap, seed: 3);

        TestWorlds.RunTicks(simulation, 100);

        Assert.Contains(Bots(simulation), bot => bot.Position != DividedMap.Bots.Single(s => s.Name == bot.Name).Position);
    }

    [Fact]
    public void SameSeed_GivesSameBotPositions()
    {
        var first = TestWorlds.Simulation(DividedMap, seed: 11);
        var second = TestWorlds.Simulation(DividedMap, seed: 11);

        TestWorlds.RunTicks(first, 300);
        TestWorlds.RunTicks(second, 300);

        Assert.Equal(Bots(first).Select(b => b.Position), Bots(second).Select(b => b.Position));
    }

    [Fact]
    public void RealTestMap_BotsStayOnWalkableTiles()
    {
        // Smoke test on the shipped map: only invariants, nothing tied to its layout.
        var map = WorldMapLoader.Load(WorldPaths.MapFile(RepositoryPaths.Data, "campo_de_testes"));
        var simulation = TestWorlds.Simulation(map, seed: 5);

        for (int tick = 0; tick < 1000; tick++)
        {
            simulation.ProcessTick();
            Assert.All(Bots(simulation), bot => Assert.True(simulation.World.Collision.IsWalkable(bot.Position)));
        }
    }

    private static List<WorldEntity> Bots(GameSimulation simulation) =>
        simulation.World.Entities.Where(e => e.Kind == EntityKind.Bot).ToList();
}
