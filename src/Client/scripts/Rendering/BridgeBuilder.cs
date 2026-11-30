using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Turns wooden floor over water into a bridge: a railing (posts, handrail and mid rail) on every
/// edge that <see cref="BridgeEdges"/> finds, a fascia board under the deck edge and piles going
/// down into the river. All bridges are one mesh (one draw call).
/// </summary>
public static class BridgeBuilder
{
    private const float Inset = 0.06f;
    private const float HandrailHeight = 1.0f;
    private const float MidRailHeight = 0.55f;
    private const float PileDepth = 1.1f;
    private static readonly Color Rail = new(0.42f, 0.30f, 0.19f);
    private static readonly Color Post = new(0.34f, 0.24f, 0.15f);
    private static readonly Color Pile = new(0.25f, 0.19f, 0.13f);

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.9f,
    };

    public static MeshInstance3D? Build(CollisionMap collision, GroundMap ground)
    {
        var edges = BridgeEdges.Find(collision, ground);
        if (edges.Count == 0)
            return null;

        var parts = new PartList();
        var posts = new HashSet<Vector2I>();
        foreach (var (tile, side) in edges)
            AddEdge(parts, tile, side, posts);
        return new MeshInstance3D { Name = "Bridges", Mesh = MeshMerger.MergeFlat(parts.Parts, 0.012f, SharedMaterial) };
    }

    private static void AddEdge(PartList parts, TilePosition tile, Direction side, HashSet<Vector2I> posts)
    {
        var outward = new Vector3(side.DX, 0f, side.DZ);
        var along = new Vector3(-side.DZ, 0f, side.DX);
        var center = TileSpace.Center(tile);
        var railLine = center + (outward * (0.5f - Inset));
        var turn = new Basis(Vector3.Up, side.DX != 0 ? Mathf.Pi / 2f : 0f);

        parts.Box(new Vector3(1.04f, 0.08f, 0.09f), Rail, railLine + (Vector3.Up * HandrailHeight), turn, 0.5f);
        parts.Box(new Vector3(1f, 0.06f, 0.05f), Rail.Darkened(0.08f), railLine + (Vector3.Up * MidRailHeight), turn, 0.5f);
        parts.Box(new Vector3(1f, 0.3f, 0.08f), Post, center + (outward * 0.5f) + (Vector3.Down * 0.15f), turn, 0.3f); // fascia

        foreach (float end in new[] { -0.5f, 0.5f })
        {
            var at = railLine + (along * end);
            // Neighbouring edges share their end posts; the key is the post's spot in 10 cm steps.
            if (!posts.Add(new Vector2I(Mathf.RoundToInt(at.X * 10f), Mathf.RoundToInt(at.Z * 10f))))
                continue;
            parts.Box(new Vector3(0.12f, HandrailHeight + 0.12f, 0.12f), Post, at + (Vector3.Up * ((HandrailHeight + 0.12f) / 2f)), null, 0.4f);
            parts.Box(new Vector3(0.15f, 0.05f, 0.15f), Post.Darkened(0.1f), at + (Vector3.Up * (HandrailHeight + 0.14f)), null, 0.2f);
        }

        // A pile under every other tile along the edge, down into the river bed.
        if (((tile.X + tile.Z) & 1) == 0)
        {
            parts.Shape(new CylinderMesh { TopRadius = 0.1f, BottomRadius = 0.11f, Height = PileDepth, RadialSegments = 6, Rings = 1 },
                Pile, center + (outward * 0.52f) + (Vector3.Down * (PileDepth / 2f)), null, 0.4f);
        }
    }
}
