using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Procedural look-dev shapes for trees and rocks (ADR 0005), each following its identity card:
/// pine is a tall dark spire, ash a round light crown on pale bark, red cedar flat teal tiers on red
/// bark. Few segments on purpose: faceted low-poly, a few hundred triangles each.
/// </summary>
public static class ResourceShapes
{
    private static readonly Color PineLeaves = new(0.13f, 0.32f, 0.18f);
    private static readonly Color PineBark = new(0.36f, 0.30f, 0.26f);
    private static readonly Color AshLeaves = new(0.36f, 0.55f, 0.25f);
    private static readonly Color AshBark = new(0.72f, 0.70f, 0.64f);
    private static readonly Color CedarLeaves = new(0.20f, 0.42f, 0.40f);
    private static readonly Color CedarBark = new(0.55f, 0.24f, 0.14f);
    private static readonly Color StumpTop = new(0.70f, 0.58f, 0.40f);
    private static readonly Color RockGrey = new(0.47f, 0.46f, 0.43f);
    private static readonly Color SpentRockGrey = new(0.38f, 0.37f, 0.35f);
    private static readonly Color CopperVein = new(0.80f, 0.42f, 0.18f);
    private static readonly Color TinVein = new(0.70f, 0.76f, 0.82f);
    private static readonly Color IronVein = new(0.22f, 0.22f, 0.25f);

    public static List<MeshPart> Pine()
    {
        var parts = new List<MeshPart> { Trunk(PineBark, 0.16f, 1.3f) };
        float[] radius = { 1.0f, 0.82f, 0.62f, 0.42f };
        float[] height = { 1.3f, 1.1f, 0.95f, 0.85f };
        float[] center = { 1.35f, 1.95f, 2.5f, 3.0f };
        for (int i = 0; i < radius.Length; i++)
        {
            var color = i % 2 == 0 ? PineLeaves : PineLeaves.Lightened(0.06f);
            parts.Add(Part(Cone(radius[i], height[i], 8), color, new Vector3(0f, center[i], 0f), yawDegrees: i * 23f));
        }

        return parts;
    }

    public static List<MeshPart> Ash()
    {
        var parts = new List<MeshPart>
        {
            Trunk(AshBark, 0.2f, 2.0f),
            Part(Branch(), AshBark, new Vector3(0.28f, 1.75f, 0f), rollDegrees: -35f),
        };
        (Vector3 At, float Radius, float Shade)[] blobs =
        {
            (new Vector3(0f, 2.5f, 0f), 1.1f, 0f),
            (new Vector3(0.65f, 2.2f, 0.3f), 0.78f, -0.05f),
            (new Vector3(-0.6f, 2.3f, -0.25f), 0.82f, -0.03f),
            (new Vector3(0.05f, 3.1f, -0.1f), 0.72f, 0.05f),
            (new Vector3(-0.15f, 2.25f, 0.62f), 0.65f, -0.02f),
        };
        foreach (var (at, radius, shade) in blobs)
            parts.Add(Part(Blob(radius, 8, 5), AshLeaves.Lightened(shade), at));
        return parts;
    }

    public static List<MeshPart> RedCedar()
    {
        var parts = new List<MeshPart> { Trunk(CedarBark, 0.24f, 2.6f) };
        for (int i = 0; i < 4; i++)
        {
            var tier = new CylinderMesh
            {
                TopRadius = 0.55f - (i * 0.1f), BottomRadius = 1.15f - (i * 0.17f), Height = 0.42f,
                RadialSegments = 7, Rings = 0,
            };
            parts.Add(Part(tier, CedarLeaves.Lightened(i * 0.03f), new Vector3(0f, 1.2f + (i * 0.58f), 0f), yawDegrees: i * 31f));
        }

        parts.Add(Part(Cone(0.3f, 0.5f, 7), CedarLeaves.Lightened(0.12f), new Vector3(0f, 3.25f, 0f)));
        return parts;
    }

    public static List<MeshPart> Stump() => new()
    {
        Part(new CylinderMesh { TopRadius = 0.28f, BottomRadius = 0.36f, Height = 0.4f, RadialSegments = 7, Rings = 0 }, PineBark, new Vector3(0f, 0.2f, 0f)),
        Part(new CylinderMesh { TopRadius = 0.26f, BottomRadius = 0.26f, Height = 0.03f, RadialSegments = 7, Rings = 0 }, StumpTop, new Vector3(0f, 0.41f, 0f)),
        Part(new BoxMesh { Size = new Vector3(0.12f, 0.12f, 0.35f) }, PineBark, new Vector3(0.22f, 0.06f, 0.2f), yawDegrees: 40f),
    };

    /// <summary>A boulder with a small stone at its side; ore rocks get matte veins (Rule of Glow).</summary>
    public static List<MeshPart> Rock(string typeId, bool depleted)
    {
        float scale = depleted ? 0.6f : 1f;
        var grey = depleted ? SpentRockGrey : RockGrey;
        var boulderCenter = new Vector3(0f, 0.32f * scale, 0f);
        var boulderRadii = new Vector3(1.15f, 0.85f, 0.95f) * 0.55f * scale;
        var parts = new List<MeshPart>
        {
            new(Blob(0.55f * scale, 7, 4), grey, Scaled(boulderCenter, boulderRadii / (0.55f * scale))),
            Part(Blob(0.24f * scale, 6, 3), grey.Darkened(0.06f), new Vector3(0.5f, 0.1f, 0.3f) * scale),
        };
        if (depleted || VeinColor(typeId) is not Color vein)
            return parts;

        // Flattened patches lying on the boulder's surface, facing out, so the ore reads from the
        // usual camera angle. Matte: ores never glow at rest (Rule of Glow).
        foreach (var direction in new[] { new Vector3(0.6f, 0.7f, 0.4f), new Vector3(-0.5f, 0.6f, 0.6f), new Vector3(0.1f, 0.9f, -0.5f), new Vector3(-0.7f, 0.4f, -0.4f), new Vector3(0.7f, 0.3f, -0.5f) })
        {
            var unit = direction.Normalized();
            var onSurface = boulderCenter + (unit * boulderRadii);
            var facing = Basis.LookingAt(-unit, unit.Cross(Vector3.Right).LengthSquared() > 0.01f ? Vector3.Right : Vector3.Forward);
            var patch = new Transform3D(facing * Basis.FromScale(new Vector3(1f, 1f, 0.35f)), onSurface);
            parts.Add(new MeshPart(Blob(0.13f, 6, 3), vein, patch, JitterScale: 0.25f));
        }

        return parts;
    }

    private static Color? VeinColor(string typeId) => typeId switch
    {
        "rock_copper" => CopperVein,
        "rock_tin" => TinVein,
        "rock_iron" => IronVein,
        _ => null,
    };

    private static MeshPart Trunk(Color bark, float radius, float height) =>
        Part(new CylinderMesh { TopRadius = radius * 0.75f, BottomRadius = radius, Height = height, RadialSegments = 6, Rings = 0 },
            bark, new Vector3(0f, height / 2f, 0f));

    private static CylinderMesh Branch() =>
        new() { TopRadius = 0.05f, BottomRadius = 0.09f, Height = 0.8f, RadialSegments = 5, Rings = 0 };

    private static CylinderMesh Cone(float radius, float height, int segments) =>
        new() { TopRadius = 0f, BottomRadius = radius, Height = height, RadialSegments = segments, Rings = 0 };

    private static SphereMesh Blob(float radius, int segments, int rings) =>
        new() { Radius = radius, Height = radius * 2f, RadialSegments = segments, Rings = rings };

    private static MeshPart Part(PrimitiveMesh mesh, Color color, Vector3 at, float yawDegrees = 0f, float rollDegrees = 0f)
    {
        var basis = Basis.FromEuler(new Vector3(0f, Mathf.DegToRad(yawDegrees), Mathf.DegToRad(rollDegrees)));
        return new MeshPart(mesh, color, new Transform3D(basis, at));
    }

    private static Transform3D Scaled(Vector3 at, Vector3 scale) => new(Basis.FromScale(scale), at);
}
