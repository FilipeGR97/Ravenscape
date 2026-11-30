using Godot;
using Ravenscape.Client.CameraControl;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Picks the graphics preset (saved choice, or <c>-- --graphics=low|medium|high</c> for one run) and
/// applies it to the viewport, environment, sun, camera and world. F4 switches to the next preset
/// and remembers it. Looks only: nothing here touches the game simulation.
/// </summary>
public partial class GraphicsController : Node
{
    private const Key CycleKey = Key.F4;
    private const string Argument = "--graphics=";
    private const string SettingsPath = "user://graphics.cfg";
    private const string Section = "graphics";
    private const string PresetKey = "preset";

    private WorldEnvironment _environment = null!;
    private DirectionalLight3D _sun = null!;
    private OrbitCamera _camera = null!;
    private WorldRenderer _world = null!;

    public GraphicsSettings Current { get; private set; } = GraphicsSettings.Medium;

    /// <summary>Raised when the player switches preset (not on start), so the chat can say so.</summary>
    public event Action<GraphicsSettings>? Changed;

    public void Configure(WorldEnvironment environment, DirectionalLight3D sun, OrbitCamera camera, WorldRenderer world)
    {
        _environment = environment;
        _sun = sun;
        _camera = camera;
        _world = world;
        Apply(FromCommandLine() ?? Saved() ?? GraphicsSettings.Medium);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_world is null || @event is not InputEventKey { Pressed: true, Echo: false, Keycode: CycleKey })
            return;
        Apply(Current.Next);
        Save(Current);
        Changed?.Invoke(Current);
    }

    private void Apply(GraphicsSettings settings)
    {
        Current = settings;
        var viewport = GetViewport();
        viewport.Msaa3D = settings.Msaa;
        viewport.Scaling3DMode = settings.RenderScale < 1f ? Viewport.Scaling3DModeEnum.Fsr : Viewport.Scaling3DModeEnum.Bilinear;
        viewport.Scaling3DScale = settings.RenderScale;

        RenderingServer.DirectionalShadowAtlasSetSize(settings.ShadowAtlasSize, true);
        _sun.DirectionalShadowMode = settings.ShadowSplits switch
        {
            1 => DirectionalLight3D.ShadowMode.Orthogonal,
            2 => DirectionalLight3D.ShadowMode.Parallel2Splits,
            _ => DirectionalLight3D.ShadowMode.Parallel4Splits,
        };
        _sun.DirectionalShadowMaxDistance = settings.ShadowDistance;

        var environment = _environment.Environment;
        environment.SsaoEnabled = settings.Ssao;
        environment.SsaoRadius = 1.2f;
        environment.SsaoIntensity = 1.4f;
        environment.SsaoPower = 1.5f;
        // Bloom only above the emission threshold: flames and lantern glass, never lit surfaces (Rule of Glow).
        environment.GlowEnabled = settings.Bloom;
        environment.GlowHdrThreshold = 1.3f;
        environment.GlowIntensity = 0.7f;
        environment.GlowBloom = 0f;
        environment.GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Additive;

        _camera.Camera.Far = settings.DrawDistance;
        _world.ApplyGraphics(settings);
        GD.Print($"[Graphics] Preset: {settings.Id}");
    }

    private static GraphicsSettings? FromCommandLine()
    {
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            if (!argument.StartsWith(Argument, StringComparison.Ordinal))
                continue;
            if (GraphicsSettings.Find(argument[Argument.Length..]) is { } preset)
                return preset;
            GD.PushWarning($"Ignoring {argument}; expected one of: {string.Join(", ", GraphicsSettings.All.Select(p => p.Id))}.");
        }

        return null;
    }

    private static GraphicsSettings? Saved()
    {
        var config = new ConfigFile();
        var result = config.Load(SettingsPath);
        if (result == Error.FileNotFound)
            return null;
        if (result != Error.Ok)
        {
            GD.PushWarning($"Could not read {SettingsPath} ({result}); using the default graphics preset.");
            return null;
        }

        return GraphicsSettings.Find((string)config.GetValue(Section, PresetKey, string.Empty));
    }

    private static void Save(GraphicsSettings settings)
    {
        var config = new ConfigFile();
        config.SetValue(Section, PresetKey, settings.Id);
        var result = config.Save(SettingsPath);
        if (result != Error.Ok)
            GD.PushWarning($"Could not save the graphics preset to {SettingsPath} ({result}).");
    }
}
