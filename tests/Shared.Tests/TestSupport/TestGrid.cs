using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.TestSupport;

/// <summary>Builds a collision map from ASCII rows: '.' floor, '#' wall, 'D' door.</summary>
public static class TestGrid
{
    public static CollisionMap Parse(params string[] rows)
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
}
