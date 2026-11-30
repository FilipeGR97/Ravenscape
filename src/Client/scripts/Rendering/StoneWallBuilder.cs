using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Walls that belong to no building (ruins, the line of stones before the wilderness, the edge of
/// the world) drawn as dry-stone walls: rough blocks stacked in courses, with a broken, uneven top.
/// A few block patterns are built once and repeated with MultiMesh (one draw call each), turned and
/// sized per tile so no two neighbours match. The edge of the world stays whole and tall.
/// </summary>
public static class StoneWallBuilder
{
    private const int Variants = 4;
    private const float Height = 2.4f;
    private static readonly Color Stone = new(0.43f, 0.43f, 0.41f);
    private static readonly Color Moss = new(0.36f, 0.40f, 0.28f);

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.95f,
    };

    private static Mesh[]? _variants;

    /// <param name="keepWhole">Tiles that must stay full height, e.g. a wall that carries a torch.</param>
    public static Node3D Build(CollisionMap collision, IReadOnlyCollection<TilePosition> tiles, IReadOnlySet<TilePosition> keepWhole)
    {
        _variants ??= Enumerable.Range(0, Variants).Select(BuildVariant).ToArray();
        var root = new Node3D { Name = "StoneWalls" };
        foreach (var group in tiles.GroupBy(tile => (int)(Hash(tile, 1) * Variants)))
            root.AddChild(Instanced(_variants[group.Key], group.ToList(), collision, keepWhole));
        return root;
    }

    private static MultiMeshInstance3D Instanced(Mesh mesh, List<TilePosition> tiles, CollisionMap collision, IReadOnlySet<TilePosition> keepWhole)
    {
        // UseColors must be set before InstanceCount, or Godot allocates no colour buffer.
        var multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = mesh,
        };
        multiMesh.InstanceCount = tiles.Count;
        for (int i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            bool edge = tile.X == 0 || tile.Z == 0 || tile.X == collision.Width - 1 || tile.Z == collision.Height - 1;
            // Ruins crumble to different heights; the edge of the world is kept whole.
            float height = edge || keepWhole.Contains(tile) ? 1.05f : Mathf.Lerp(0.55f, 1f, Hash(tile, 2));
            float yaw = Mathf.FloorToInt(Hash(tile, 3) * 4f) * (Mathf.Pi / 2f);
            float tint = 0.9f + (Hash(tile, 4) * 0.18f);
            var basis = new Basis(Vector3.Up, yaw).Scaled(new Vector3(1f, height, 1f));
            multiMesh.SetInstanceTransform(i, new Transform3D(basis, TileSpace.Center(tile)));
            multiMesh.SetInstanceColor(i, new Color(tint, tint, tint * 0.97f));
        }

        return new MultiMeshInstance3D { Multimesh = multiMesh, MaterialOverride = SharedMaterial };
    }

    /// <summary>Courses of one or two big rough blocks; each variant drops a different top block.</summary>
    private static Mesh BuildVariant(int variant)
    {
        var parts = new PartList();
        var random = new RandomNumberGenerator { Seed = (ulong)(9137 + variant) };
        const int courses = 3;
        float courseHeight = Height / courses;
        for (int course = 0; course < courses; course++)
        {
            int blocks = course % 2 == 0 ? 1 : 2;
            float width = 1f / blocks;
            for (int b = 0; b < blocks; b++)
            {
                bool top = course == courses - 1;
                if (top && random.Randf() < 0.45f)
                    continue; // Fallen stone: the broken top.
                var size = new Vector3(
                    width - random.RandfRange(0.03f, 0.08f),
                    courseHeight - random.RandfRange(0.02f, 0.07f),
                    random.RandfRange(0.82f, 0.96f));
                var center = new Vector3(
                    -0.5f + (width * (b + 0.5f)) + random.RandfRange(-0.02f, 0.02f),
                    (course * courseHeight) + (size.Y / 2f),
                    random.RandfRange(-0.04f, 0.04f));
                float shade = random.RandfRange(0.86f, 1.1f);
                var color = course == 0 ? Stone.Lerp(Moss, 0.45f) * shade : Stone * shade;
                var tilt = new Basis(Vector3.Up, random.RandfRange(-0.08f, 0.08f))
                    * new Basis(Vector3.Right, random.RandfRange(-0.05f, 0.05f))
                    * new Basis(Vector3.Back, random.RandfRange(-0.05f, 0.05f));
                parts.Box(size, color, center, tilt);
            }
        }

        return MeshMerger.MergeFlat(parts.Parts, 0.04f, SharedMaterial);
    }

    /// <summary>Deterministic noise in [0, 1).</summary>
    private static float Hash(TilePosition tile, int salt)
    {
        uint h = (uint)(tile.X * 374761393) ^ (uint)(tile.Z * 668265263) ^ (uint)(salt * 2246822519);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h ^ (h >> 16)) / ((float)uint.MaxValue + 1f);
    }
}
