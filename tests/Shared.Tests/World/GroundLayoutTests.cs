using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class GroundLayoutTests
{
    // '.' grass, ',' path, ':' stone, '#' wall, '~' water. North is the first row (−Z).
    private static GroundLayout Layout(params string[] rows)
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
                    ',' => (TileKind.Floor, GroundKind.Path),
                    ':' => (TileKind.Floor, GroundKind.Stone),
                    '#' => (TileKind.Wall, GroundKind.Stone),
                    '~' => (TileKind.Water, GroundKind.Riverbed),
                    _ => (TileKind.Floor, GroundKind.Grass),
                };
            }
        }

        return new GroundLayout(new CollisionMap(width, rows.Length, tiles), new GroundMap(width, rows.Length, ground));
    }

    [Fact]
    public void Grass_HasNoOverlay()
    {
        var surface = Layout("...", "...", "...").At(new TilePosition(1, 1));

        Assert.Equal(GroundKind.Grass, surface.Underlay);
        Assert.Null(surface.Overlay);
        Assert.Equal(OverlayShape.None, surface.Shape);
    }

    [Fact]
    public void PathInsideARoad_IsFullAndSitsOnWornGround()
    {
        var surface = Layout(",,,", ",,,", ",,,").At(new TilePosition(1, 1));

        Assert.Equal(OverlayShape.Full, surface.Shape);
        Assert.Equal(GroundKind.Path, surface.Overlay);
        Assert.Equal(GroundLayout.WornGround, surface.Underlay);
    }

    [Fact]
    public void OuterCornerOfAPavedArea_IsCut()
    {
        // The north-west tile of a 2×2 paved block has grass on its north, west and north-west.
        var layout = Layout("....", ".::.", ".::.", "....");

        var surface = layout.At(new TilePosition(1, 1));

        Assert.Equal(OverlayShape.CutCorner, surface.Shape);
        Assert.Equal(TileCorner.NorthWest, surface.Corner);
        Assert.Equal(GroundKind.Stone, surface.Overlay);
    }

    [Fact]
    public void InnerBendOfARoad_IsFilled()
    {
        // An L-shaped road: the grass tile inside the bend has path to its north and to its west.
        var layout = Layout(
            ",,,",
            ",..",
            ",..");

        var surface = layout.At(new TilePosition(1, 1));

        Assert.Equal(OverlayShape.CornerOnly, surface.Shape);
        Assert.Equal(TileCorner.NorthWest, surface.Corner);
        Assert.Equal(GroundKind.Path, surface.Overlay);
        Assert.Equal(GroundKind.Grass, surface.Underlay);
    }

    [Fact]
    public void DiagonalStaircase_BecomesASmoothBand()
    {
        var layout = Layout(
            ",...",
            ",,..",
            ".,,.",
            "..,,");

        // The grass tile at (1, 0) sits between path to its west and path below: filled.
        Assert.Equal(OverlayShape.CornerOnly, layout.At(new TilePosition(1, 0)).Shape);
        Assert.Equal(TileCorner.SouthWest, layout.At(new TilePosition(1, 0)).Corner);
        // The step tile at (1, 1) has grass on its north-east side: cut there.
        Assert.Equal(OverlayShape.CutCorner, layout.At(new TilePosition(1, 1)).Shape);
        Assert.Equal(TileCorner.NorthEast, layout.At(new TilePosition(1, 1)).Corner);
    }

    [Fact]
    public void SingleTileStub_StaysSquare()
    {
        var surface = Layout("...", ".,.", "...").At(new TilePosition(1, 1));

        Assert.Equal(OverlayShape.Full, surface.Shape);
    }

    [Fact]
    public void DifferentPavings_DoNotFillTheBend()
    {
        var surface = Layout(",,,", ":..", ":..").At(new TilePosition(1, 1));

        Assert.Equal(OverlayShape.None, surface.Shape);
    }

    [Fact]
    public void PathMeetingAnotherPaving_StaysSquare()
    {
        // A path running into a stone square: the square's north-west corner touches the path,
        // so it is not rounded off even though grass lies to its north.
        var layout = Layout(
            "....",
            ".,::",
            "..::");

        Assert.Equal(OverlayShape.Full, layout.At(new TilePosition(2, 1)).Shape);
    }

    [Fact]
    public void WallsAndTheMapEdge_NeitherCutNorFill()
    {
        // A paved courtyard corner against walls stays square, as does a road at the map edge.
        var courtyard = Layout("###", "#::", "#::");
        var edge = Layout(",,", ",,");

        Assert.Equal(OverlayShape.Full, courtyard.At(new TilePosition(1, 1)).Shape);
        Assert.Equal(OverlayShape.Full, edge.At(new TilePosition(0, 0)).Shape);
        Assert.Equal(OverlayShape.None, Layout(",#.", ",..", "...").At(new TilePosition(1, 1)).Shape);
    }

    [Fact]
    public void Water_IsNeverPaved()
    {
        var surface = Layout(",,,", ",~~", ",~~").At(new TilePosition(1, 1));

        Assert.Equal(OverlayShape.None, surface.Shape);
        Assert.Equal(GroundKind.Riverbed, surface.Underlay);
    }
}
