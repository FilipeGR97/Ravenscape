using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Lamp posts and wall torches from the map's decorations. Their meshes are built once and shared;
/// each carries a <see cref="FireLight"/>. A lamp post stands on a wall tile that would otherwise
/// be drawn as a plain block (<see cref="WorldRenderer"/> skips those).
/// </summary>
public static class DecorationBuilder
{
    private const float TorchHeight = 1.85f;
    private static readonly Color Iron = new(0.17f, 0.16f, 0.16f);
    private static readonly Color PostWood = new(0.33f, 0.24f, 0.16f);
    private static readonly Color BaseStone = new(0.56f, 0.54f, 0.50f);
    private static readonly Color Cloth = new(0.22f, 0.17f, 0.12f);
    private static readonly Vector3 LanternCenter = new(0f, 2.15f, 0.42f);

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.85f,
    };

    /// <summary>The lantern's glass is a world light source: warm and self-lit (Rule of Glow exception).</summary>
    private static readonly Material GlassMaterial = new StandardMaterial3D
    {
        AlbedoColor = new Color(1f, 0.80f, 0.45f),
        EmissionEnabled = true,
        Emission = new Color(1f, 0.70f, 0.35f),
        EmissionEnergyMultiplier = 1.6f,
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
    };

    private static Mesh? _lampPost;
    private static Mesh? _torch;

    public static Node3D Build(IReadOnlyList<MapDecoration> decorations)
    {
        var root = new Node3D { Name = "Decorations" };
        foreach (var decoration in decorations)
        {
            var node = decoration.Kind switch
            {
                DecorationKinds.LampPost => LampPost(),
                DecorationKinds.WallTorch => WallTorch(),
                _ => null, // Unknown kinds never get here: the data validator rejects them.
            };
            if (node is null)
                continue;
            var outward = new Vector3(decoration.Facing.DX, 0f, decoration.Facing.DZ);
            node.Transform = new Transform3D(PartList.Facing(outward), TileSpace.Center(decoration.Position));
            root.AddChild(node);
        }

        return root;
    }

    /// <summary>True for decorations that take the whole tile, so the plain wall block is not drawn.</summary>
    public static bool ReplacesWall(MapDecoration decoration) => decoration.Kind == DecorationKinds.LampPost;

    private static Node3D LampPost()
    {
        var lamp = new Node3D { Name = "LampPost" };
        lamp.AddChild(new MeshInstance3D { Mesh = _lampPost ??= BuildLampPost() });
        lamp.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(0.22f, 0.3f, 0.22f) },
            Position = LanternCenter,
            MaterialOverride = GlassMaterial,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        var fire = FireLight.Create(0f, 8f, 1.3f, 1.3f);
        fire.Position = LanternCenter;
        lamp.AddChild(fire);
        return lamp;
    }

    private static Node3D WallTorch()
    {
        var torch = new Node3D { Name = "WallTorch" };
        torch.AddChild(new MeshInstance3D { Mesh = _torch ??= BuildTorch() });
        var fire = FireLight.Create(0.3f, 6.5f, 1.4f, 1.1f);
        fire.Position = new Vector3(0f, TorchHeight + 0.24f, 0.78f);
        torch.AddChild(fire);
        return torch;
    }

    /// <summary>Stone footing, wooden post, iron arm and a hanging lantern frame (the arm points to +Z).</summary>
    private static Mesh BuildLampPost()
    {
        var parts = new PartList();
        parts.Box(new Vector3(0.5f, 0.24f, 0.5f), BaseStone, new Vector3(0f, 0.12f, 0f));
        parts.Box(new Vector3(0.36f, 0.12f, 0.36f), BaseStone.Darkened(0.06f), new Vector3(0f, 0.3f, 0f), null, 0.5f);
        parts.Shape(new CylinderMesh { TopRadius = 0.065f, BottomRadius = 0.085f, Height = 2.4f, RadialSegments = 6, Rings = 1 },
            PostWood, new Vector3(0f, 1.55f, 0f), null, 0.3f);
        parts.Box(new Vector3(0.05f, 0.05f, 0.52f), Iron, new Vector3(0f, 2.55f, 0.2f), null, 0f);
        parts.Box(new Vector3(0.04f, 0.28f, 0.04f), Iron, new Vector3(0f, 2.42f, 0.03f), new Basis(Vector3.Right, Mathf.DegToRad(40f)), 0f); // brace
        parts.Box(new Vector3(0.02f, 0.12f, 0.02f), Iron, new Vector3(0f, 2.47f, LanternCenter.Z), null, 0f);                              // hook

        var lantern = LanternCenter;
        parts.Shape(new CylinderMesh { TopRadius = 0.02f, BottomRadius = 0.21f, Height = 0.12f, RadialSegments = 4, Rings = 1 },
            Iron, lantern + new Vector3(0f, 0.22f, 0f), new Basis(Vector3.Up, Mathf.Pi / 4f), 0f);
        parts.Box(new Vector3(0.28f, 0.03f, 0.28f), Iron, lantern + new Vector3(0f, -0.165f, 0f), null, 0f);
        foreach (var (x, z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
            parts.Box(new Vector3(0.03f, 0.33f, 0.03f), Iron, lantern + new Vector3(x * 0.12f, 0f, z * 0.12f), null, 0f);
        return MeshMerger.MergeFlat(parts.Parts, 0.008f, SharedMaterial);
    }

    /// <summary>A wall plate and bracket on the wall face (+Z side of the tile) holding a leaning torch.</summary>
    private static Mesh BuildTorch()
    {
        var parts = new PartList();
        parts.Box(new Vector3(0.14f, 0.24f, 0.03f), Iron, new Vector3(0f, TorchHeight - 0.05f, 0.515f), null, 0f);
        parts.Box(new Vector3(0.05f, 0.05f, 0.24f), Iron, new Vector3(0f, TorchHeight - 0.08f, 0.63f), null, 0f);
        parts.Shape(new CylinderMesh { TopRadius = 0.05f, BottomRadius = 0.04f, Height = 0.06f, RadialSegments = 6, Rings = 1 },
            Iron, new Vector3(0f, TorchHeight - 0.05f, 0.74f), null, 0f); // ring
        var lean = new Basis(Vector3.Right, Mathf.DegToRad(18f));
        parts.Shape(new CylinderMesh { TopRadius = 0.035f, BottomRadius = 0.025f, Height = 0.5f, RadialSegments = 6, Rings = 1 },
            PostWood, new Vector3(0f, TorchHeight, 0.74f), lean, 0.3f);
        parts.Shape(new CylinderMesh { TopRadius = 0.05f, BottomRadius = 0.045f, Height = 0.1f, RadialSegments = 6, Rings = 1 },
            Cloth, new Vector3(0f, TorchHeight + 0.2f, 0.78f), lean, 0.3f);
        return MeshMerger.MergeFlat(parts.Parts, 0.006f, SharedMaterial);
    }
}
