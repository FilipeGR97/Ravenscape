using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Builds the ground as one mesh per 64×64 chunk, in the two layers of <see cref="GroundLayout"/>:
/// natural ground takes the average colour of the tiles around each corner, so grass fades into
/// sand or dirt; paths, paving and planks keep their own colour up to a crisp edge, cut on the
/// diagonal where the layout rounds a bend. <see cref="TerrainMaterial"/> paints the fine detail.
/// Colours are provisional look-dev values (art bible, section 6).
/// </summary>
public static class TerrainBuilder
{
    public const int ChunkSize = 64;
    public const float RiverbedDepth = -0.6f;

    /// <summary>Paving darkens slightly where it meets other ground, like a worn kerb.</summary>
    private const float BorderShade = 0.86f;
    private const float NaturalVariation = 0.08f;
    private const float PavedVariation = 0.04f;

    private static readonly Dictionary<GroundKind, Color> GroundColors = new()
    {
        [GroundKind.Grass] = new Color(0.37f, 0.52f, 0.26f),
        [GroundKind.Path] = new Color(0.62f, 0.50f, 0.34f),
        [GroundKind.Stone] = new Color(0.58f, 0.57f, 0.54f),
        [GroundKind.Sand] = new Color(0.82f, 0.74f, 0.54f),
        [GroundKind.Dirt] = new Color(0.50f, 0.42f, 0.33f),
        [GroundKind.WildGround] = new Color(0.27f, 0.27f, 0.24f),
        [GroundKind.Wood] = new Color(0.52f, 0.37f, 0.24f),
        [GroundKind.Riverbed] = new Color(0.20f, 0.30f, 0.30f),
        [GroundKind.ForestFloor] = new Color(0.25f, 0.35f, 0.19f),
    };

    // Corner offsets from the tile's own (X, Z), in TileCorner order.
    private static readonly (int X, int Z)[] CornerOffsets = { (0, 0), (1, 0), (1, 1), (0, 1) };

    public static IEnumerable<MeshInstance3D> BuildChunks(WorldMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        var grid = new SurfaceGrid(map);
        var material = TerrainMaterial.Create();

        for (int cz = 0; cz < map.Collision.Height; cz += ChunkSize)
        {
            for (int cx = 0; cx < map.Collision.Width; cx += ChunkSize)
                yield return new MeshInstance3D { Mesh = BuildChunk(grid, cx, cz), MaterialOverride = material };
        }
    }

    public static Color ColorOf(GroundKind kind) => GroundColors[kind];

    private static ArrayMesh BuildChunk(SurfaceGrid grid, int startX, int startZ)
    {
        int width = Math.Min(ChunkSize, grid.Width - startX);
        int height = Math.Min(ChunkSize, grid.Height - startZ);
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);

        for (int z = startZ; z < startZ + height; z++)
        {
            for (int x = startX; x < startX + width; x++)
                AddTile(surface, grid, new TilePosition(x, z));
        }

        surface.Index();
        return surface.Commit();
    }

    /// <summary>
    /// Two triangles per tile. The split runs along the diagonal that does not touch the shaped
    /// corner, so the triangle holding that corner can take the other layer.
    /// </summary>
    private static void AddTile(SurfaceTool surface, SurfaceGrid grid, TilePosition tile)
    {
        var look = grid.At(tile);
        bool splitNorthWestToSouthEast = look.Corner is TileCorner.NorthEast or TileCorner.SouthWest;
        var (first, second) = splitNorthWestToSouthEast
            ? (new[] { TileCorner.NorthWest, TileCorner.NorthEast, TileCorner.SouthEast }, new[] { TileCorner.NorthWest, TileCorner.SouthEast, TileCorner.SouthWest })
            : (new[] { TileCorner.NorthWest, TileCorner.NorthEast, TileCorner.SouthWest }, new[] { TileCorner.NorthEast, TileCorner.SouthEast, TileCorner.SouthWest });

        AddTriangle(surface, grid, tile, look, first);
        AddTriangle(surface, grid, tile, look, second);
    }

    private static void AddTriangle(SurfaceTool surface, SurfaceGrid grid, TilePosition tile, TileSurface look, TileCorner[] corners)
    {
        bool atCorner = Array.IndexOf(corners, look.Corner) >= 0;
        bool paved = look.Shape switch
        {
            OverlayShape.Full => true,
            OverlayShape.CutCorner => !atCorner,
            OverlayShape.CornerOnly => atCorner,
            _ => false,
        };

        var points = new Vector3[3];
        for (int i = 0; i < 3; i++)
        {
            var (dx, dz) = CornerOffsets[(int)corners[i]];
            points[i] = new Vector3(tile.X + dx, grid.CornerHeight(tile.X + dx, tile.Z + dz), tile.Z + dz);
        }

        // Keep every triangle wound like the rest of the ground so none is culled from above.
        int[] order = (points[1] - points[0]).Cross(points[2] - points[0]).Y > 0f ? new[] { 0, 2, 1 } : new[] { 0, 1, 2 };
        foreach (int i in order)
        {
            int x = (int)points[i].X;
            int z = (int)points[i].Z;
            if (paved && look.Overlay is { } overlay)
            {
                surface.SetColor(PavedColor(grid, overlay, x, z));
                surface.SetUV(new Vector2((float)PatternOf(overlay), 0f));
            }
            else
            {
                surface.SetColor(NaturalColor(grid, x, z));
                surface.SetUV(new Vector2((float)GroundPattern.Natural, 0f));
            }

            // The ground is flat (riverbeds barely dip), so the normal is straight up. Setting it
            // explicitly avoids depending on triangle winding for lighting.
            surface.SetNormal(Vector3.Up);
            surface.AddVertex(points[i]);
        }
    }

    /// <summary>A natural corner takes the average underlay of the (up to) four tiles touching it.</summary>
    private static Color NaturalColor(SurfaceGrid grid, int x, int z)
    {
        var sum = new Color(0, 0, 0);
        for (int dz = -1; dz <= 0; dz++)
        {
            for (int dx = -1; dx <= 0; dx++)
                sum += GroundColors[grid.At(new TilePosition(x + dx, z + dz)).Underlay];
        }

        return Varied(sum / 4f, x, z, NaturalVariation);
    }

    private static Color PavedColor(SurfaceGrid grid, GroundKind overlay, int x, int z)
    {
        var color = Varied(GroundColors[overlay], x, z, PavedVariation);
        return grid.IsPavingBorder(overlay, x, z) ? color * BorderShade : color;
    }

    private static GroundPattern PatternOf(GroundKind overlay) => overlay switch
    {
        GroundKind.Stone => GroundPattern.Cobbles,
        GroundKind.Wood => GroundPattern.Planks,
        _ => GroundPattern.Path,
    };

    private static Color Varied(Color color, int x, int z, float amount)
    {
        float variation = (Hash(x, z) - 0.5f) * amount; // Subtle hand-painted unevenness.
        return new Color(color.R + variation, color.G + variation, color.B + (variation * 0.5f));
    }

    // Deterministic per-corner noise in [0, 1): the terrain looks the same every run.
    private static float Hash(int x, int z)
    {
        uint h = (uint)(x * 374761393) ^ (uint)(z * 668265263);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h ^ (h >> 16)) / (float)uint.MaxValue;
    }
}
