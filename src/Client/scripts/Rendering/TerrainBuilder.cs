using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Builds the ground as one mesh per 64×64 chunk (two triangles per tile). Corner colours blend
/// the four tiles around them, so paths fade into grass like painted terrain, and riverbeds sink
/// under the water. Colours are provisional look-dev values (art bible, section 6).
/// </summary>
public static class TerrainBuilder
{
    public const int ChunkSize = 64;
    public const float RiverbedDepth = -0.6f;

    private static readonly Dictionary<GroundKind, Color> GroundColors = new()
    {
        [GroundKind.Grass] = new Color(0.40f, 0.58f, 0.28f),
        [GroundKind.Path] = new Color(0.62f, 0.50f, 0.34f),
        [GroundKind.Stone] = new Color(0.66f, 0.63f, 0.57f),
        [GroundKind.Sand] = new Color(0.82f, 0.74f, 0.54f),
        [GroundKind.Dirt] = new Color(0.50f, 0.42f, 0.33f),
        [GroundKind.WildGround] = new Color(0.27f, 0.27f, 0.24f),
        [GroundKind.Wood] = new Color(0.48f, 0.34f, 0.22f),
        [GroundKind.Riverbed] = new Color(0.20f, 0.30f, 0.30f),
    };

    public static IEnumerable<MeshInstance3D> BuildChunks(WorldMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        var material = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            VertexColorIsSrgb = true,
            Roughness = 0.95f,
        };

        for (int cz = 0; cz < map.Collision.Height; cz += ChunkSize)
        {
            for (int cx = 0; cx < map.Collision.Width; cx += ChunkSize)
                yield return new MeshInstance3D { Mesh = BuildChunk(map, cx, cz), MaterialOverride = material };
        }
    }

    public static Color ColorOf(GroundKind kind) => GroundColors[kind];

    private static ArrayMesh BuildChunk(WorldMap map, int startX, int startZ)
    {
        int width = Math.Min(ChunkSize, map.Collision.Width - startX);
        int height = Math.Min(ChunkSize, map.Collision.Height - startZ);
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);

        for (int z = startZ; z < startZ + height; z++)
        {
            for (int x = startX; x < startX + width; x++)
            {
                // Two triangles per tile; vertices sit on tile corners.
                AddCorner(surface, map, x, z);
                AddCorner(surface, map, x + 1, z);
                AddCorner(surface, map, x, z + 1);
                AddCorner(surface, map, x + 1, z);
                AddCorner(surface, map, x + 1, z + 1);
                AddCorner(surface, map, x, z + 1);
            }
        }

        surface.Index();
        return surface.Commit();
    }

    /// <summary>A corner takes the average colour of the (up to) four tiles touching it.</summary>
    private static void AddCorner(SurfaceTool surface, WorldMap map, int x, int z)
    {
        var sum = new Color(0, 0, 0);
        int water = 0;
        for (int dz = -1; dz <= 0; dz++)
        {
            for (int dx = -1; dx <= 0; dx++)
            {
                var tile = new TilePosition(x + dx, z + dz);
                sum += GroundColors[map.Ground.At(tile)];
                if (map.Collision.GetTile(tile) == TileKind.Water && map.Collision.Contains(tile))
                    water++;
            }
        }

        var color = sum / 4f;
        float variation = (Hash(x, z) - 0.5f) * 0.08f; // Subtle hand-painted unevenness.
        color = new Color(color.R + variation, color.G + variation, color.B + (variation * 0.5f));

        // Only corners fully surrounded by water sink, so banks slope gently into the river.
        float y = water == 4 ? RiverbedDepth : 0f;
        surface.SetColor(color);
        // The ground is flat (riverbeds barely dip), so the normal is straight up. Setting it
        // explicitly avoids depending on triangle winding for lighting.
        surface.SetNormal(Vector3.Up);
        surface.AddVertex(new Vector3(x, y, z));
    }

    // Deterministic per-corner noise in [0, 1): the terrain looks the same every run.
    private static float Hash(int x, int z)
    {
        uint h = (uint)(x * 374761393) ^ (uint)(z * 668265263);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h ^ (h >> 16)) / (float)uint.MaxValue;
    }
}
