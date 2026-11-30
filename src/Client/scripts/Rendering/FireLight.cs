using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// A burning flame as the art bible asks for torches and fires: a small flame, a soft halo and a
/// point light without shadows, all flickering by noise. The halo always shows; the real light is
/// switched by <see cref="LightBudget"/>, so only the nearest few cost anything (budget: 4–6
/// dynamic lights). Fires are world light sources, so they may glow (Rule of Glow).
/// </summary>
public partial class FireLight : Node3D
{
    public const string Group = "fire_lights";

    private const float FadeSpeed = 3f;
    private static readonly Color FlameOuter = new(1f, 0.50f, 0.12f);
    private static readonly Color FlameInner = new(1f, 0.85f, 0.45f);
    private static readonly Color LightColor = new(1f, 0.62f, 0.30f);

    private static readonly Material OuterMaterial = FlameMaterial(FlameOuter, 2.2f);
    private static readonly Material InnerMaterial = FlameMaterial(FlameInner, 3f);
    private static readonly Material HaloMaterial = CreateHaloMaterial();

    private float _flameHeight;
    private float _range;
    private float _energy;
    private float _haloSize;
    private float _seed;
    private float _time;
    private float _lit;
    private float _litTarget;
    private OmniLight3D _light = null!;
    private Node3D? _flame;
    private MeshInstance3D _halo = null!;

    /// <param name="flameHeight">0 for a flame hidden inside something (a lantern's glass shows instead).</param>
    public static FireLight Create(float flameHeight, float range, float energy, float haloSize) => new()
    {
        Name = "FireLight",
        _flameHeight = flameHeight,
        _range = range,
        _energy = energy,
        _haloSize = haloSize,
    };

    /// <summary>Whether this fire gets a real light; the switch fades so lights never pop.</summary>
    public void SetLit(bool lit) => _litTarget = lit ? 1f : 0f;

    public override void _Ready()
    {
        AddToGroup(Group);
        // Fixed per place, so two torches side by side never flicker in step.
        _seed = Mathf.PosMod((GlobalPosition.X * 12.9898f) + (GlobalPosition.Z * 78.233f), 100f);

        if (_flameHeight > 0f)
        {
            _flame = new Node3D();
            _flame.AddChild(Cone(_flameHeight, _flameHeight * 0.38f, OuterMaterial, 0f));
            _flame.AddChild(Cone(_flameHeight * 0.6f, _flameHeight * 0.22f, InnerMaterial, -_flameHeight * 0.12f));
            AddChild(_flame);
        }

        _halo = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(_haloSize, _haloSize) },
            MaterialOverride = HaloMaterial,
            Position = new Vector3(0f, _flameHeight * 0.4f, 0f),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(_halo);

        _light = new OmniLight3D
        {
            Position = new Vector3(0f, (_flameHeight * 0.5f) + 0.15f, 0f),
            LightColor = LightColor,
            OmniRange = _range,
            LightEnergy = 0f,
            ShadowEnabled = false,
            Visible = false,
        };
        AddChild(_light);
    }

    public override void _Process(double delta)
    {
        float step = (float)delta;
        _time += step;
        _lit = Mathf.MoveToward(_lit, _litTarget, FadeSpeed * step);

        float t = _time + _seed;
        float flicker = (Mathf.Sin(t * 9.1f) * 0.45f) + (Mathf.Sin(t * 21.7f) * 0.3f) + (Mathf.Sin(t * 3.3f) * 0.25f);
        _light.Visible = _lit > 0.001f;
        _light.LightEnergy = _energy * _lit * (1f + (flicker * 0.18f));
        if (_flame is not null)
            _flame.Scale = new Vector3(1f - (flicker * 0.06f), 1f + (flicker * 0.14f), 1f - (flicker * 0.06f));
        float halo = 1f + (flicker * 0.07f);
        _halo.Scale = new Vector3(halo, halo, halo);
    }

    private static MeshInstance3D Cone(float height, float radius, Material material, float y) => new()
    {
        Mesh = new CylinderMesh { TopRadius = 0f, BottomRadius = radius, Height = height, RadialSegments = 6, Rings = 1 },
        Position = new Vector3(0f, y + (height / 2f), 0f),
        MaterialOverride = material,
        CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
    };

    private static Material FlameMaterial(Color color, float energy) => new StandardMaterial3D
    {
        AlbedoColor = color,
        EmissionEnabled = true,
        Emission = color,
        EmissionEnergyMultiplier = energy,
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
    };

    /// <summary>A soft round glow that always faces the camera and adds light, never darkens.</summary>
    private static Material CreateHaloMaterial()
    {
        var gradient = new Gradient();
        gradient.SetColor(0, new Color(1f, 1f, 1f, 1f));
        gradient.SetColor(1, new Color(1f, 1f, 1f, 0f));
        gradient.AddPoint(0.35f, new Color(1f, 1f, 1f, 0.35f));
        var texture = new GradientTexture2D
        {
            Gradient = gradient,
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.5f),
            FillTo = new Vector2(0.5f, 0f),
            Width = 64,
            Height = 64,
        };
        return new StandardMaterial3D
        {
            AlbedoTexture = texture,
            AlbedoColor = new Color(1f, 0.62f, 0.28f, 0.55f),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
            DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
        };
    }
}
