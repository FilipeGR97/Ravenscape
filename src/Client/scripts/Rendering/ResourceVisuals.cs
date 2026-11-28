using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Provisional, honest placeholder art for trees and rocks (art roadmap, Patch 2): simple shapes
/// that follow each identity card's silhouette and colours. Replaced by real models after Patch 2.5.
/// </summary>
public static class ResourceVisuals
{
    private static readonly Color PineLeaves = new(0.13f, 0.32f, 0.18f);
    private static readonly Color PineBark = new(0.36f, 0.30f, 0.26f);
    private static readonly Color AshLeaves = new(0.36f, 0.55f, 0.25f);
    private static readonly Color AshBark = new(0.72f, 0.70f, 0.64f);
    private static readonly Color CedarLeaves = new(0.20f, 0.42f, 0.40f);
    private static readonly Color CedarBark = new(0.55f, 0.24f, 0.14f);
    private static readonly Color StumpTop = new(0.70f, 0.58f, 0.40f);
    private static readonly Color RockGrey = new(0.45f, 0.44f, 0.42f);
    private static readonly Color CopperVein = new(0.80f, 0.42f, 0.18f);
    private static readonly Color TinVein = new(0.70f, 0.76f, 0.82f);
    private static readonly Color IronVein = new(0.22f, 0.22f, 0.25f);

    /// <summary>Clickable height of the object, used to pick what the mouse is over.</summary>
    public static float HeightOf(string typeId, bool depleted) => typeId switch
    {
        _ when depleted && typeId.StartsWith("tree_", StringComparison.Ordinal) => 0.5f,
        _ when typeId.StartsWith("tree_", StringComparison.Ordinal) => 3.5f,
        _ when depleted => 0.5f,
        _ => 0.9f,
    };

    public static Node3D Build(string typeId, bool depleted)
    {
        var root = new Node3D();
        switch (typeId)
        {
            case "tree_pine" when !depleted:
                AddTrunk(root, PineBark, 0.18f, 1.0f);
                for (int i = 0; i < 3; i++)
                    Add(root, new CylinderMesh { TopRadius = 0f, BottomRadius = 0.85f - (i * 0.2f), Height = 1.4f }, PineLeaves, 1.3f + (i * 0.75f));
                break;
            case "tree_ash" when !depleted:
                AddTrunk(root, AshBark, 0.2f, 1.6f);
                Add(root, new SphereMesh { Radius = 1.25f, Height = 1.9f }, AshLeaves, 2.4f);
                break;
            case "tree_red_cedar" when !depleted:
                AddTrunk(root, CedarBark, 0.24f, 1.2f);
                for (int i = 0; i < 4; i++)
                    Add(root, new CylinderMesh { TopRadius = 0.55f - (i * 0.1f), BottomRadius = 1.05f - (i * 0.15f), Height = 0.45f }, CedarLeaves, 1.2f + (i * 0.55f));
                break;
            case "rock_copper":
            case "rock_tin":
            case "rock_iron":
                AddRock(root, depleted ? null : VeinColor(typeId), depleted);
                break;
            default:
                if (typeId.StartsWith("tree_", StringComparison.Ordinal))
                    AddStump(root);
                else
                    AddRock(root, null, depleted: true);
                break;
        }

        return root;
    }

    private static Color VeinColor(string typeId) => typeId switch
    {
        "rock_copper" => CopperVein,
        "rock_tin" => TinVein,
        _ => IronVein,
    };

    private static void AddTrunk(Node3D root, Color bark, float radius, float height) =>
        Add(root, new CylinderMesh { TopRadius = radius * 0.8f, BottomRadius = radius, Height = height }, bark, height / 2f);

    private static void AddStump(Node3D root)
    {
        Add(root, new CylinderMesh { TopRadius = 0.28f, BottomRadius = 0.34f, Height = 0.4f }, PineBark, 0.2f);
        Add(root, new CylinderMesh { TopRadius = 0.27f, BottomRadius = 0.27f, Height = 0.02f }, StumpTop, 0.41f);
    }

    private static void AddRock(Node3D root, Color? vein, bool depleted)
    {
        float scale = depleted ? 0.6f : 1f;
        var rock = Add(root, new SphereMesh { Radius = 0.55f * scale, Height = 0.8f * scale, RadialSegments = 7, Rings = 4 }, RockGrey, 0.3f * scale);
        rock.Scale = new Vector3(1.1f, 1f, 0.9f);
        if (vein is not Color color)
            return;

        // Matte veins: ores never glow at rest (Rule of Glow).
        foreach (var offset in new[] { new Vector3(0.25f, 0.45f, 0.2f), new Vector3(-0.2f, 0.35f, 0.3f), new Vector3(0.05f, 0.55f, -0.25f) })
        {
            var spot = Add(root, new SphereMesh { Radius = 0.12f, Height = 0.18f, RadialSegments = 6, Rings = 3 }, color, 0f);
            spot.Position = offset;
        }
    }

    private static MeshInstance3D Add(Node3D root, Mesh mesh, Color color, float y)
    {
        var instance = new MeshInstance3D
        {
            Mesh = mesh,
            Position = new Vector3(0f, y, 0f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = color, Roughness = 0.9f },
        };
        root.AddChild(instance);
        return instance;
    }
}
