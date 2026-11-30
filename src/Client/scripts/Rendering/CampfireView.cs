using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>A lit campfire: a ring of stones, crossed logs and a <see cref="FireLight"/>.</summary>
public partial class CampfireView : Node3D
{
    private const float FlameHeight = 0.6f;
    private const float LightRange = 6f;
    private const float LightEnergy = 1.6f;
    private const float HaloSize = 1.8f;
    private const int Stones = 7;
    private static readonly Color LogColor = new(0.35f, 0.22f, 0.12f);
    private static readonly Color CharColor = new(0.12f, 0.10f, 0.09f);
    private static readonly Color StoneColor = new(0.50f, 0.49f, 0.46f);

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.9f,
    };

    private static Mesh? _mesh;

    public override void _Ready()
    {
        AddChild(new MeshInstance3D { Mesh = _mesh ??= BuildMesh() });
        var fire = FireLight.Create(FlameHeight, LightRange, LightEnergy, HaloSize);
        fire.Position = new Vector3(0f, 0.1f, 0f);
        AddChild(fire);
    }

    private static Mesh BuildMesh()
    {
        var parts = new PartList();
        for (int i = 0; i < Stones; i++)
        {
            float angle = i * Mathf.Tau / Stones;
            var at = new Vector3(Mathf.Cos(angle) * 0.36f, 0.05f, Mathf.Sin(angle) * 0.36f);
            parts.Shape(new SphereMesh { Radius = 0.09f, Height = 0.12f, RadialSegments = 5, Rings = 2 }, StoneColor, at, new Basis(Vector3.Up, angle));
        }

        for (int i = 0; i < 3; i++)
        {
            var lean = new Basis(Vector3.Up, i * Mathf.Tau / 3f) * new Basis(Vector3.Right, Mathf.DegToRad(70f));
            parts.Shape(new CylinderMesh { TopRadius = 0.05f, BottomRadius = 0.065f, Height = 0.55f, RadialSegments = 5, Rings = 1 },
                LogColor, new Vector3(0f, 0.12f, 0f), lean);
        }

        parts.Shape(new CylinderMesh { TopRadius = 0.2f, BottomRadius = 0.24f, Height = 0.03f, RadialSegments = 7, Rings = 1 },
            CharColor, new Vector3(0f, 0.015f, 0f), null, 0f);
        return MeshMerger.MergeFlat(parts.Parts, 0.01f, SharedMaterial);
    }
}
