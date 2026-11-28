using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// A lit campfire: logs, a flickering flame and a small light without shadows (art bible:
/// torches and fires are cheap point lights + glow). Fires are world light sources, so they may glow.
/// </summary>
public partial class CampfireView : Node3D
{
    private const float LightRange = 6f;
    private const float BaseEnergy = 1.6f;
    private const float FlickerSpeed = 9f;
    private static readonly Color FlameColor = new(1f, 0.55f, 0.15f);
    private static readonly Color LogColor = new(0.35f, 0.22f, 0.12f);

    private OmniLight3D _light = null!;
    private MeshInstance3D _flame = null!;
    private float _time;

    public override void _Ready()
    {
        for (int i = 0; i < 3; i++)
        {
            AddChild(new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0.07f, BottomRadius = 0.07f, Height = 0.7f },
                Position = new Vector3(0f, 0.08f, 0f),
                RotationDegrees = new Vector3(90f, i * 60f, 0f),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = LogColor },
            });
        }

        _flame = new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = 0f, BottomRadius = 0.22f, Height = 0.6f },
            Position = new Vector3(0f, 0.4f, 0f),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = FlameColor,
                EmissionEnabled = true,
                Emission = FlameColor,
                EmissionEnergyMultiplier = 2f,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            },
        };
        AddChild(_flame);

        _light = new OmniLight3D
        {
            Position = new Vector3(0f, 0.8f, 0f),
            LightColor = FlameColor,
            OmniRange = LightRange,
            LightEnergy = BaseEnergy,
            ShadowEnabled = false,
        };
        AddChild(_light);
    }

    public override void _Process(double delta)
    {
        _time += (float)delta;
        float flicker = (Mathf.Sin(_time * FlickerSpeed) * 0.5f) + (Mathf.Sin(_time * FlickerSpeed * 2.3f) * 0.3f);
        _light.LightEnergy = BaseEnergy + (flicker * 0.35f);
        _flame.Scale = new Vector3(1f, 1f + (flicker * 0.12f), 1f);
    }
}
