using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// What a graphics preset changes (art bible, section 13): shadows, grass density, SSAO, bloom,
/// anti-aliasing, draw distance and how many fires cast real light. Medium is the target look
/// (60 FPS on a GTX 1650 at 1080p); Low and High trade looks for speed either way.
/// </summary>
public sealed record GraphicsSettings(
    string Id,
    int ShadowSplits,
    float ShadowDistance,
    int ShadowAtlasSize,
    bool Ssao,
    bool Bloom,
    Viewport.Msaa Msaa,
    float RenderScale,
    float GrassPerTile,
    float GrassDistance,
    int MaxFireLights,
    float DrawDistance)
{
    public static GraphicsSettings Low { get; } = new(
        "low", ShadowSplits: 1, ShadowDistance: 40f, ShadowAtlasSize: 2048, Ssao: false, Bloom: false,
        Msaa: Viewport.Msaa.Disabled, RenderScale: 0.8f, GrassPerTile: 0f, GrassDistance: 0f, MaxFireLights: 2, DrawDistance: 180f);

    public static GraphicsSettings Medium { get; } = new(
        "medium", ShadowSplits: 2, ShadowDistance: 70f, ShadowAtlasSize: 4096, Ssao: true, Bloom: true,
        Msaa: Viewport.Msaa.Msaa2X, RenderScale: 1f, GrassPerTile: 2.5f, GrassDistance: 30f, MaxFireLights: 4, DrawDistance: 250f);

    public static GraphicsSettings High { get; } = new(
        "high", ShadowSplits: 4, ShadowDistance: 90f, ShadowAtlasSize: 4096, Ssao: true, Bloom: true,
        Msaa: Viewport.Msaa.Msaa4X, RenderScale: 1f, GrassPerTile: 5f, GrassDistance: 45f, MaxFireLights: 6, DrawDistance: 300f);

    /// <summary>In order from cheapest to finest; F4 walks through them. A new id needs its name in GameTextKeys.GraphicsPresetNames.</summary>
    public static IReadOnlyList<GraphicsSettings> All { get; } = new[] { Low, Medium, High };

    public static GraphicsSettings? Find(string id) => All.FirstOrDefault(p => p.Id == id);

    public GraphicsSettings Next => All[(All.ToList().IndexOf(this) + 1) % All.Count];
}
