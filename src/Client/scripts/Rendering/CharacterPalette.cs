using Godot;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// The colours behind each <see cref="CharacterAppearance"/> index: earthy, dyed-cloth medieval
/// tones that sit well against the world palette. Provisional look-dev values (ADR 0005); sizes
/// must match the counts in <see cref="CharacterAppearance"/>.
/// </summary>
public static class CharacterPalette
{
    public static readonly Color[] Hair =
    {
        new(0.16f, 0.11f, 0.08f), new(0.36f, 0.22f, 0.12f), new(0.52f, 0.25f, 0.12f),
        new(0.80f, 0.66f, 0.40f), new(0.64f, 0.62f, 0.58f), new(0.10f, 0.10f, 0.14f),
    };

    public static readonly Color[] Torso =
    {
        new(0.22f, 0.34f, 0.58f), new(0.25f, 0.42f, 0.25f), new(0.52f, 0.17f, 0.16f),
        new(0.72f, 0.54f, 0.22f), new(0.80f, 0.74f, 0.60f), new(0.17f, 0.18f, 0.26f),
    };

    public static readonly Color[] Legs =
    {
        new(0.38f, 0.27f, 0.17f), new(0.40f, 0.40f, 0.40f), new(0.19f, 0.23f, 0.36f),
        new(0.38f, 0.40f, 0.23f), new(0.15f, 0.14f, 0.14f),
    };

    public static readonly Color[] Feet =
    {
        new(0.32f, 0.20f, 0.11f), new(0.18f, 0.13f, 0.10f), new(0.55f, 0.40f, 0.25f),
    };

    public static readonly Color[] Skin =
    {
        new(0.96f, 0.80f, 0.66f), new(0.88f, 0.68f, 0.51f), new(0.74f, 0.53f, 0.37f),
        new(0.57f, 0.39f, 0.27f), new(0.42f, 0.28f, 0.20f), new(0.99f, 0.86f, 0.75f),
    };

    /// <summary>Belt and other leather trim; brass is dull metal and never glows (Rule of Glow).</summary>
    public static readonly Color Leather = new(0.22f, 0.15f, 0.10f);
    public static readonly Color Brass = new(0.60f, 0.48f, 0.25f);
    public static readonly Color Eyes = new(0.12f, 0.10f, 0.10f);
}
