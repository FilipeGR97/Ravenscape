using Godot;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// The head: skull, jaw, face (eyes, brows, nose, ears), hair and beard. A touch larger than real
/// life and with more facets than the rest of the body, because the face is where the eye lands.
/// </summary>
public static class CharacterHead
{
    /// <summary>Centre of the skull.</summary>
    private const float HeadY = 1.635f;

    public static PartList Build(CharacterAppearance look)
    {
        var parts = new PartList();
        var skin = CharacterPalette.Skin[look.SkinColor];
        var hair = CharacterPalette.Hair[look.HairColor];

        parts.Shape(new SphereMesh { Radius = 0.136f, Height = 0.3f, RadialSegments = 10, Rings = 8 }, skin, At(0f, 0f, 0f));
        parts.Box(new Vector3(0.15f, 0.07f, 0.11f), skin.Darkened(0.03f), At(0f, -0.1f, 0.035f), null, 0.4f); // jaw and chin
        parts.Box(new Vector3(0.036f, 0.055f, 0.05f), skin.Darkened(0.07f), At(0f, -0.015f, 0.134f), null, 0.3f); // nose
        foreach (int side in new[] { -1, 1 })
        {
            parts.Box(new Vector3(0.03f, 0.024f, 0.012f), CharacterPalette.Eyes, At(side * 0.047f, 0.027f, 0.127f), null, 0f);
            parts.Box(new Vector3(0.046f, 0.011f, 0.014f), hair.Darkened(0.15f), At(side * 0.047f, 0.054f, 0.126f), null, 0f);
            parts.Box(new Vector3(0.022f, 0.055f, 0.038f), skin.Darkened(0.04f), At(side * 0.132f, -0.005f, 0f), null, 0.3f); // ears
        }

        AddHair(parts, look.Hair, hair);
        AddBeard(parts, look.Beard, hair);
        return parts;
    }

    private static void AddHair(PartList parts, HairStyle style, Color hair)
    {
        switch (style)
        {
            case HairStyle.Short:
                AddHairCap(parts, hair);
                parts.Box(new Vector3(0.21f, 0.11f, 0.08f), hair, At(0f, -0.03f, -0.09f));
                break;
            case HairStyle.Long:
                AddHairCap(parts, hair);
                parts.Box(new Vector3(0.24f, 0.34f, 0.075f), hair, At(0f, -0.13f, -0.095f));
                parts.Box(new Vector3(0.05f, 0.24f, 0.085f), hair, At(0.12f, -0.08f, -0.02f));
                parts.Box(new Vector3(0.05f, 0.24f, 0.085f), hair, At(-0.12f, -0.08f, -0.02f));
                break;
            default:
                parts.Box(new Vector3(0.21f, 0.05f, 0.065f), hair, At(0f, -0.048f, -0.105f)); // a ring left at the back
                break;
        }
    }

    private static void AddHairCap(PartList parts, Color hair)
    {
        parts.Shape(new SphereMesh { Radius = 0.145f, Height = 0.145f, IsHemisphere = true, RadialSegments = 10, Rings = 3 },
            hair, At(0f, 0.022f, -0.01f), Basis.FromScale(new Vector3(1f, 0.98f, 1.06f)));
        parts.Box(new Vector3(0.18f, 0.055f, 0.035f), hair, At(0f, 0.08f, 0.114f), new Basis(Vector3.Right, Mathf.DegToRad(-35f))); // fringe
    }

    private static void AddBeard(PartList parts, BeardStyle style, Color hair)
    {
        switch (style)
        {
            case BeardStyle.Full:
                parts.Box(new Vector3(0.18f, 0.11f, 0.085f), hair, At(0f, -0.09f, 0.085f));
                parts.Shape(new PrismMesh { Size = new Vector3(0.13f, 0.08f, 0.075f) }, hair, At(0f, -0.17f, 0.1f), new Basis(Vector3.Right, Mathf.Pi));
                break;
            case BeardStyle.Moustache:
                parts.Box(new Vector3(0.09f, 0.024f, 0.026f), hair, At(0f, -0.045f, 0.137f), null, 0f);
                break;
        }
    }

    private static Vector3 At(float x, float y, float z) => new(x, HeadY + y, z);
}
