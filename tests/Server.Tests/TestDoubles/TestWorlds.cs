using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.World;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.TestDoubles;

/// <summary>Small hand-drawn maps and simulations for tests. Rows: '.' floor, '#' wall, 'D' door.</summary>
public static class TestWorlds
{
    public static readonly SimulationSettings Settings = new(TimeSpan.FromMilliseconds(600), int.MaxValue, 50);

    public static WorldMap Map(string[] rows, TilePosition spawn, params BotSpawn[] bots) =>
        new("mapa_teste", "Mapa de Teste", Grid(rows), spawn, bots);

    public static WorldMap OpenField(int size = 10) =>
        Map(Enumerable.Repeat(new string('.', size), size).ToArray(), new TilePosition(1, 1));

    public static WorldState State(long tick = 0, WorldMap? map = null)
    {
        map ??= OpenField();
        return new WorldState(map, map.PlayerSpawn, "Tester", tick);
    }

    public static GameSimulation Simulation(
        WorldMap map,
        ISaveRepository? repository = null,
        RecordingLogger? logger = null,
        int seed = 1) =>
        GameSimulation.LoadOrCreate(
            repository ?? new InMemorySaveRepository(),
            logger ?? new RecordingLogger(),
            FixedTimeProvider.Default,
            Settings,
            map,
            new Random(seed));

    public static CollisionMap Grid(string[] rows)
    {
        int width = rows[0].Length;
        var tiles = new TileKind[width * rows.Length];
        for (int z = 0; z < rows.Length; z++)
        {
            for (int x = 0; x < width; x++)
            {
                tiles[(z * width) + x] = rows[z][x] switch
                {
                    '.' => TileKind.Floor,
                    '#' => TileKind.Wall,
                    'D' => TileKind.Door,
                    var other => throw new ArgumentException($"Unknown symbol '{other}'."),
                };
            }
        }

        return new CollisionMap(width, rows.Length, tiles);
    }

    public static void RunTicks(GameSimulation simulation, int ticks)
    {
        for (int i = 0; i < ticks; i++)
            simulation.ProcessTick();
    }
}
