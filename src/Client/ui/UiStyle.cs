using Godot;

namespace Ravenscape.Client.UI;

/// <summary>
/// UI skin v1 (Patch 2.5): the palette and the reusable boxes. Dark metal, wood and parchment with
/// a matte brass accent, on the signature raven black (art bible, sections 6 and 8). Keeping every
/// colour here means a later skin touches one file.
/// </summary>
public static class UiStyle
{
    public static readonly Color RavenBlack = new(0.06f, 0.07f, 0.10f);
    public static readonly Color Wood = new(0.30f, 0.22f, 0.15f);
    public static readonly Color Parchment = new(0.92f, 0.86f, 0.72f);
    public static readonly Color Highlight = new(1f, 0.85f, 0.4f);
    public static readonly Color Iron = new(0.20f, 0.19f, 0.19f);
    public static readonly Color IronLight = new(0.38f, 0.36f, 0.34f);
    public static readonly Color IronShadow = new(0.05f, 0.05f, 0.06f);
    public static readonly Color Brass = new(0.66f, 0.54f, 0.30f);

    /// <summary>Classic stack-count yellow, readable on any icon.</summary>
    public static readonly Color StackCount = new(1f, 0.92f, 0.35f);

    public static StyleBox Panel(float alpha = 0.92f) => new UiFrameBox(alpha);

    /// <summary>A recessed slot: shadow on the top-left inner edge, light on the bottom-right (lit from top-left).</summary>
    public static StyleBoxFlat Slot(Color fill) => new()
    {
        BgColor = fill,
        BorderColor = IronShadow,
        BorderWidthLeft = 2,
        BorderWidthTop = 2,
        BorderWidthRight = 1,
        BorderWidthBottom = 1,
        CornerRadiusTopLeft = 3,
        CornerRadiusTopRight = 3,
        CornerRadiusBottomLeft = 3,
        CornerRadiusBottomRight = 3,
        ShadowColor = new Color(IronLight, 0.35f),
        ShadowSize = 0,
    };

    /// <summary>Raised wooden button with an iron edge.</summary>
    public static StyleBoxFlat Button(Color fill, bool raised = true) => new()
    {
        BgColor = fill,
        BorderColor = raised ? IronLight : IronShadow,
        BorderWidthLeft = 1,
        BorderWidthTop = 1,
        BorderWidthRight = 1,
        BorderWidthBottom = 2,
        CornerRadiusTopLeft = 3,
        CornerRadiusTopRight = 3,
        CornerRadiusBottomLeft = 3,
        CornerRadiusBottomRight = 3,
        ContentMarginLeft = 6,
        ContentMarginRight = 6,
        ContentMarginTop = 4,
        ContentMarginBottom = 4,
    };
}
