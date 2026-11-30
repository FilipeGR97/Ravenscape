using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class BridgeEdgesTests
{
    // '=' wooden floor, '.' grass, '~' water, '#' wall. North is the first row (−Z).
    private static IReadOnlyList<(TilePosition Tile, Direction Side)> Edges(params string[] rows)
    {
        int width = rows[0].Length;
        var tiles = new TileKind[width * rows.Length];
        var ground = new GroundKind[width * rows.Length];
        for (int z = 0; z < rows.Length; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (z * width) + x;
                (tiles[i], ground[i]) = rows[z][x] switch
                {
                    '=' => (TileKind.Floor, GroundKind.Wood),
                    '~' => (TileKind.Water, GroundKind.Riverbed),
                    '#' => (TileKind.Wall, GroundKind.Stone),
                    _ => (TileKind.Floor, GroundKind.Grass),
                };
            }
        }

        return BridgeEdges.Find(new CollisionMap(width, rows.Length, tiles), new GroundMap(width, rows.Length, ground));
    }

    [Fact]
    public void BridgeOverRiver_GetsRailingsOnBothWaterSides()
    {
        var edges = Edges(
            ".=.",
            "~=~",
            ".=.");

        Assert.Equal(2, edges.Count);
        Assert.Contains((new TilePosition(1, 1), Direction.West), edges);
        Assert.Contains((new TilePosition(1, 1), Direction.East), edges);
    }

    [Fact]
    public void WoodenFloorAwayFromWater_HasNoRailing()
    {
        Assert.Empty(Edges("#==#", "#==#"));
    }

    [Fact]
    public void GrassBank_HasNoRailing()
    {
        Assert.Empty(Edges(".~", ".~"));
    }

    [Fact]
    public void WaterAtTheMapEdge_DoesNotCountOutsideTheMap()
    {
        var edges = Edges("=~");

        Assert.Equal(new[] { (new TilePosition(0, 0), Direction.East) }, edges);
    }
}
