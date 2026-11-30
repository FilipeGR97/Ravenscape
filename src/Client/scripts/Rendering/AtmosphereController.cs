using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Applies the atmosphere profile of the region the player is in (data/world/atmosphere.json):
/// sun, ambient light, fog and sky. There is no day/night cycle (owner's decision): light
/// changes by place. Entering a region blends smoothly over a couple of seconds.
/// </summary>
public partial class AtmosphereController : Node
{
    /// <summary>Higher is faster; ~1.5 settles in about two to three seconds.</summary>
    private const float BlendSharpness = 1.5f;

    /// <summary>After this long the blend is closer than the eye can tell: snap and stop updating every frame.</summary>
    private const float SettleSeconds = 6f;

    private Godot.Environment? _environment;
    private DirectionalLight3D? _sun;
    private ProceduralSkyMaterial? _sky;
    private Catalog<AtmosphereProfile>? _profiles;
    private Look _current;
    private Look _target;
    private bool _hasLook;
    private float _blendingFor = SettleSeconds;

    public void Configure(GameContent content, WorldEnvironment world, DirectionalLight3D sun)
    {
        _profiles = content.Atmospheres;
        _environment = world.Environment;
        _sun = sun;
        _sky = _environment.Sky?.SkyMaterial as ProceduralSkyMaterial;

        // Ambient comes from the profile, not from the sky, so dark places stay dark but readable.
        _environment.AmbientLightSource = Godot.Environment.AmbientSource.Color;
        _environment.FogEnabled = true;
    }

    /// <summary>Sets the atmosphere to blend towards. The first call applies it instantly.</summary>
    public void SetAtmosphere(string profileId)
    {
        if (_profiles is null || !_profiles.TryGet(profileId, out var profile))
            return;

        var target = Look.From(profile);
        if (_hasLook && target == _target)
            return; // Same place: called every snapshot, nothing to restart.
        _target = target;
        _blendingFor = 0f;
        if (!_hasLook)
        {
            _current = _target;
            _hasLook = true;
            Apply(_current);
        }
    }

    public override void _Process(double delta)
    {
        if (!_hasLook || _blendingFor >= SettleSeconds)
            return;
        _blendingFor += (float)delta;
        if (_blendingFor >= SettleSeconds)
        {
            _current = _target;
            Apply(_current);
            return;
        }

        float t = 1f - Mathf.Exp(-BlendSharpness * (float)delta);
        _current = Look.Lerp(_current, _target, t);
        Apply(_current);
    }

    private void Apply(Look look)
    {
        if (_environment is null || _sun is null)
            return;

        _sun.LightColor = look.SunColor;
        _sun.LightEnergy = look.SunEnergy;
        _environment.AmbientLightColor = look.AmbientColor;
        _environment.AmbientLightEnergy = look.AmbientEnergy;
        _environment.FogLightColor = look.FogColor;
        _environment.FogDensity = look.FogDensity;
        if (_sky is not null)
        {
            _sky.SkyTopColor = look.SkyTop;
            _sky.SkyHorizonColor = look.SkyHorizon;
            _sky.GroundHorizonColor = look.SkyHorizon;
            _sky.GroundBottomColor = look.FogColor;
        }
    }

    /// <summary>Everything that blends between regions, as engine values.</summary>
    private readonly record struct Look(
        Color SunColor, float SunEnergy, Color AmbientColor, float AmbientEnergy,
        Color FogColor, float FogDensity, Color SkyTop, Color SkyHorizon)
    {
        public static Look From(AtmosphereProfile p) => new(
            Color.FromHtml(p.SunColor),
            p.SunEnergy,
            Color.FromHtml(p.AmbientColor),
            // The brightness floor keeps every place playable, however dark its mood.
            Mathf.Max(p.AmbientEnergy, p.MinBrightness),
            Color.FromHtml(p.FogColor),
            p.FogDensity,
            Color.FromHtml(p.SkyTopColor),
            Color.FromHtml(p.SkyHorizonColor));

        public static Look Lerp(Look a, Look b, float t) => new(
            a.SunColor.Lerp(b.SunColor, t),
            Mathf.Lerp(a.SunEnergy, b.SunEnergy, t),
            a.AmbientColor.Lerp(b.AmbientColor, t),
            Mathf.Lerp(a.AmbientEnergy, b.AmbientEnergy, t),
            a.FogColor.Lerp(b.FogColor, t),
            Mathf.Lerp(a.FogDensity, b.FogDensity, t),
            a.SkyTop.Lerp(b.SkyTop, t),
            a.SkyHorizon.Lerp(b.SkyHorizon, t));
    }
}
