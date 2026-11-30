using Godot;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// The seven body parts of a person, modelled in place on a 1.8 m figure standing at the origin and
/// facing +Z: head and hair, jaw, torso, arms, hands, legs and feet. Low-poly facets with a slightly
/// large head and broad shoulders, so the silhouette reads from the high camera (art bible).
/// Equipment will replace parts in Patch 4, the classic way.
/// </summary>
public static class CharacterParts
{
    public const float HipHeight = 0.92f;
    public const float HipOffset = 0.10f;
    public const float ShoulderHeight = 1.40f;
    public const float ShoulderOffset = 0.215f;

    private const int Sides = 8;

    /// <summary>Head, hair, jaw and torso: everything that moves with the hips.</summary>
    public static PartList Body(CharacterAppearance look)
    {
        var parts = new PartList();
        var torso = CharacterPalette.Torso[look.TorsoColor];
        var skin = CharacterPalette.Skin[look.SkinColor];
        var flat = Basis.FromScale(new Vector3(1f, 1f, 0.7f));

        // The hem flares wide and round enough that the thighs stay inside it.
        var hemShape = Basis.FromScale(new Vector3(1f, 1f, 0.85f));
        parts.Shape(Tapered(0.15f, 0.155f, 0.14f), CharacterPalette.Legs[look.LegsColor], new Vector3(0f, 0.92f, 0f), flat);
        parts.Shape(Tapered(0.185f, 0.225f, 0.22f), torso, new Vector3(0f, 0.85f, 0f), hemShape);         // tunic hem
        parts.Shape(Tapered(0.2f, 0.158f, 0.5f), torso, new Vector3(0f, 1.2f, 0f), flat);              // chest to waist
        parts.Shape(Ball(0.082f), torso, new Vector3(0.2f, 1.4f, 0f));                                  // shoulders
        parts.Shape(Ball(0.082f), torso, new Vector3(-0.2f, 1.4f, 0f));
        parts.Shape(Tapered(0.09f, 0.115f, 0.05f), torso.Darkened(0.12f), new Vector3(0f, 1.45f, 0f), flat, 0.3f); // collar
        parts.Shape(Tapered(0.19f, 0.19f, 0.05f), CharacterPalette.Leather, new Vector3(0f, 0.97f, 0f), hemShape, 0.3f);
        parts.Box(new Vector3(0.05f, 0.04f, 0.02f), CharacterPalette.Brass, new Vector3(0f, 0.97f, 0.165f), null, 0f);
        parts.Shape(Tapered(0.058f, 0.064f, 0.09f), skin, new Vector3(0f, 1.49f, 0f));                   // neck

        AddHead(parts, look, skin);
        AddJaw(parts, look);
        return parts;
    }

    /// <summary>Sleeve and hand of one arm; <paramref name="side"/> is +1 for the left (+X), −1 for the right.</summary>
    public static PartList Arm(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        var sleeve = CharacterPalette.Torso[look.TorsoColor];
        var lean = new Basis(Vector3.Back, side * Mathf.DegToRad(4f));
        parts.Shape(Tapered(0.068f, 0.056f, 0.3f), sleeve, new Vector3(side * 0.225f, 1.25f, 0f), lean);
        // A slight bend at the elbow: straight arms read as stiff.
        var forearm = lean * new Basis(Vector3.Right, Mathf.DegToRad(-12f));
        parts.Shape(Tapered(0.056f, 0.047f, 0.27f), sleeve.Darkened(0.06f), new Vector3(side * 0.237f, 0.97f, 0.03f), forearm);
        parts.Shape(Ball(0.05f, 0.1f), CharacterPalette.Skin[look.SkinColor], new Vector3(side * 0.242f, 0.80f, 0.06f));
        return parts;
    }

    /// <summary>Trouser leg, boot and foot of one leg.</summary>
    public static PartList Leg(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        var legs = CharacterPalette.Legs[look.LegsColor];
        var feet = CharacterPalette.Feet[look.FeetColor];
        float x = side * HipOffset;
        parts.Shape(Tapered(0.09f, 0.072f, 0.42f), legs, new Vector3(x, 0.69f, 0f));
        parts.Shape(Tapered(0.07f, 0.058f, 0.28f), legs, new Vector3(x, 0.37f, 0f));
        parts.Shape(Tapered(0.074f, 0.07f, 0.2f), feet, new Vector3(x, 0.16f, 0f));                  // boot shaft
        parts.Box(new Vector3(0.115f, 0.08f, 0.24f), feet, new Vector3(x, 0.04f, 0.045f));
        parts.Box(new Vector3(0.1f, 0.06f, 0.06f), feet.Darkened(0.1f), new Vector3(x, 0.035f, 0.17f), null, 0.5f);
        return parts;
    }

    /// <summary>Centre of the head; every head and jaw piece is placed from it.</summary>
    private const float HeadY = 1.6f;

    private static void AddHead(PartList parts, CharacterAppearance look, Color skin)
    {
        var hair = CharacterPalette.Hair[look.HairColor];
        // More facets on the head than anywhere else: the face is where the eye lands.
        parts.Shape(new SphereMesh { Radius = 0.126f, Height = 0.285f, RadialSegments = 10, Rings = 8 }, skin, At(0f, 0f, 0f));
        parts.Box(new Vector3(0.034f, 0.05f, 0.045f), skin.Darkened(0.06f), At(0f, -0.015f, 0.126f), null, 0.3f); // nose
        foreach (int side in new[] { -1, 1 })
        {
            parts.Box(new Vector3(0.028f, 0.022f, 0.012f), CharacterPalette.Eyes, At(side * 0.044f, 0.025f, 0.12f), null, 0f);
            parts.Box(new Vector3(0.042f, 0.009f, 0.012f), hair.Darkened(0.1f), At(side * 0.044f, 0.05f, 0.119f), null, 0f);
            parts.Box(new Vector3(0.02f, 0.05f, 0.035f), skin, At(side * 0.123f, 0f, 0f), null, 0.3f); // ears
        }

        switch (look.Hair)
        {
            case HairStyle.Short:
                AddHairCap(parts, hair);
                parts.Box(new Vector3(0.2f, 0.1f, 0.07f), hair, At(0f, -0.025f, -0.085f));
                break;
            case HairStyle.Long:
                AddHairCap(parts, hair);
                parts.Box(new Vector3(0.23f, 0.32f, 0.07f), hair, At(0f, -0.125f, -0.09f));
                parts.Box(new Vector3(0.045f, 0.22f, 0.08f), hair, At(0.112f, -0.075f, -0.02f));
                parts.Box(new Vector3(0.045f, 0.22f, 0.08f), hair, At(-0.112f, -0.075f, -0.02f));
                break;
            default:
                parts.Box(new Vector3(0.2f, 0.05f, 0.06f), hair, At(0f, -0.045f, -0.1f)); // ring left at the back
                break;
        }
    }

    private static void AddHairCap(PartList parts, Color hair)
    {
        parts.Shape(new SphereMesh { Radius = 0.134f, Height = 0.134f, IsHemisphere = true, RadialSegments = 10, Rings = 3 },
            hair, At(0f, 0.02f, -0.008f), Basis.FromScale(new Vector3(1f, 0.95f, 1.06f)));
        parts.Box(new Vector3(0.17f, 0.05f, 0.03f), hair, At(0f, 0.075f, 0.108f), new Basis(Vector3.Right, Mathf.DegToRad(-35f)));
    }

    private static void AddJaw(PartList parts, CharacterAppearance look)
    {
        var hair = CharacterPalette.Hair[look.HairColor];
        switch (look.Beard)
        {
            case BeardStyle.Full:
                parts.Box(new Vector3(0.17f, 0.1f, 0.08f), hair, At(0f, -0.08f, 0.08f));
                parts.Shape(new PrismMesh { Size = new Vector3(0.12f, 0.07f, 0.07f) }, hair, At(0f, -0.155f, 0.095f), new Basis(Vector3.Right, Mathf.Pi));
                break;
            case BeardStyle.Moustache:
                parts.Box(new Vector3(0.085f, 0.022f, 0.025f), hair, At(0f, -0.042f, 0.128f), null, 0f);
                break;
        }
    }

    private static Vector3 At(float x, float y, float z) => new(x, HeadY + y, z);

    private static CylinderMesh Tapered(float top, float bottom, float height) =>
        new() { TopRadius = top, BottomRadius = bottom, Height = height, RadialSegments = Sides, Rings = 1 };

    private static SphereMesh Ball(float radius, float? height = null) =>
        new() { Radius = radius, Height = height ?? radius * 2f, RadialSegments = 6, Rings = 4 };
}
