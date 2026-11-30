using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class WaterDepthMapTests
{
    // A river six tiles wide running east-west between two banks ('.' land, '~' water).
    private static readonly string[] River =
    {
        "....",
        "~~~~",
        "~~~~",
        "~~~~",
        "~~~~",
        "~~~~",
        "~~~~",
        "....",
    };

    private static WaterDepthMap Depth(int maxDistance, params string[] rows)
    {
        int width = rows[0].Length;
        var tiles = new TileKind[width * rows.Length];
        for (int z = 0; z < rows.Length; z++)
        {
            for (int x = 0; x < width; x++)
                tiles[(z * width) + x] = rows[z][x] == '~' ? TileKind.Water : TileKind.Floor;
        }

        return new WaterDepthMap(new CollisionMap(width, rows.Length, tiles), maxDistance);
    }

    [Fact]
    public void Land_IsZero_AndWaterTouchingLand_IsOne()
    {
        var depth = Depth(5, River);

        Assert.Equal(0, depth.DistanceAt(new TilePosition(1, 0)));
        Assert.Equal(1, depth.DistanceAt(new TilePosition(1, 1)));
        Assert.Equal(1, depth.DistanceAt(new TilePosition(1, 6)));
    }

    [Fact]
    public void MiddleOfASixTileRiver_IsThreeTilesFromLand()
    {
        var depth = Depth(5, River);

        Assert.Equal(new[] { 1, 2, 3, 3, 2, 1 }, Enumerable.Range(1, 6).Select(z => depth.DistanceAt(new TilePosition(2, z))));
    }

    [Fact]
    public void Corners_RiseFromTheBankToTheMiddle()
    {
        var depth = Depth(5, River);

        Assert.Equal(new[] { 0, 1, 2, 3, 2, 1, 0 }, Enumerable.Range(1, 7).Select(z => depth.CornerDistance(2, z)));
    }

    [Fact]
    public void DiagonalLand_CountsAsOneStep()
    {
        var depth = Depth(5, ".~~", "~~~", "~~~");

        Assert.Equal(1, depth.DistanceAt(new TilePosition(1, 1)));
        Assert.Equal(2, depth.DistanceAt(new TilePosition(2, 2)));
    }

    [Fact]
    public void Distances_StopAtTheCap()
    {
        var depth = Depth(2, River);

        Assert.Equal(2, depth.DistanceAt(new TilePosition(2, 3)));
        Assert.Equal(2, depth.CornerDistance(2, 4));
    }

    [Fact]
    public void ALake_WithNoLand_IsDeepEverywhere()
    {
        var depth = Depth(3, "~~", "~~");

        Assert.Equal(3, depth.DistanceAt(new TilePosition(0, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Depth(0, "~"));
    }
}
