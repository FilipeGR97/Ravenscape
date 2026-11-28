using Godot;

namespace Ravenscape.Client.UI;

/// <summary>
/// Functional, provisional UI look (dark metal + wood tones from the art bible). The real UI
/// skin comes in Patch 2.5; keeping styles here means swapping it touches one file.
/// </summary>
public static class UiStyle
{
    public static readonly Color RavenBlack = new(0.06f, 0.07f, 0.10f);
    public static readonly Color Wood = new(0.30f, 0.22f, 0.15f);
    public static readonly Color Parchment = new(0.92f, 0.86f, 0.72f);
    public static readonly Color Highlight = new(1f, 0.85f, 0.4f);

    public static StyleBoxFlat Panel(float alpha = 0.85f) => new()
    {
        BgColor = new Color(RavenBlack, alpha),
        BorderColor = new Color(Wood, alpha),
        BorderWidthLeft = 2,
        BorderWidthRight = 2,
        BorderWidthTop = 2,
        BorderWidthBottom = 2,
        CornerRadiusTopLeft = 6,
        CornerRadiusTopRight = 6,
        CornerRadiusBottomLeft = 6,
        CornerRadiusBottomRight = 6,
        ContentMarginLeft = 10,
        ContentMarginRight = 10,
        ContentMarginTop = 8,
        ContentMarginBottom = 8,
    };

    public static StyleBoxFlat Slot(Color fill) => new()
    {
        BgColor = fill,
        BorderColor = new Color(0f, 0f, 0f, 0.6f),
        BorderWidthLeft = 1,
        BorderWidthRight = 1,
        BorderWidthTop = 1,
        BorderWidthBottom = 1,
        CornerRadiusTopLeft = 4,
        CornerRadiusTopRight = 4,
        CornerRadiusBottomLeft = 4,
        CornerRadiusBottomRight = 4,
    };
}
