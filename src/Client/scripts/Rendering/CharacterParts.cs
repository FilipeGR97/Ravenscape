using Godot;
using Ravenscape.Shared.Animation;
using Ravenscape.Shared.Protocol;
using static Ravenscape.Shared.Animation.BodyProportions;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// The body of a person, piece by piece, each piece bound to one <see cref="CharacterBone"/>.
/// Modelled in place on a 1.8 m figure standing at the origin and facing +Z, with the joints at
/// <see cref="BodyProportions"/>. Low-poly facets, a slightly large head, a chest wider than the
/// waist and big readable hands and boots, so the silhouette reads from the high camera (art
/// bible). Ball joints at the elbows and knees hide the seams when the limbs bend. Equipment will
/// replace pieces in Patch 4, the classic way.
/// </summary>
public static class CharacterParts
{
    private const int LimbSides = 8;
    private const int TrunkSides = 10;

    public static IReadOnlyList<(CharacterBone Bone, PartList Parts)> Build(CharacterAppearance look)
    {
        var list = new List<(CharacterBone, PartList)>
        {
            (CharacterBone.Hips, Hips(look)),
            (CharacterBone.Spine, Chest(look)),
            (CharacterBone.Head, CharacterHead.Build(look)),
        };
        foreach (int side in new[] { 1, -1 })
        {
            bool left = side > 0;
            list.Add((left ? CharacterBone.UpperArmLeft : CharacterBone.UpperArmRight, UpperArm(look, side)));
            list.Add((left ? CharacterBone.ForearmLeft : CharacterBone.ForearmRight, Forearm(look, side)));
            list.Add((left ? CharacterBone.ThighLeft : CharacterBone.ThighRight, Thigh(look, side)));
            list.Add((left ? CharacterBone.ShinLeft : CharacterBone.ShinRight, Shin(look, side)));
            list.Add((left ? CharacterBone.FootLeft : CharacterBone.FootRight, Foot(look, side)));
        }

        return list;
    }

    /// <summary>Seat of the trousers, the tunic's flared hem and the belt.</summary>
    private static PartList Hips(CharacterAppearance look)
    {
        var parts = new PartList();
        var torso = CharacterPalette.Torso[look.TorsoColor];
        var hemShape = Basis.FromScale(new Vector3(1f, 1f, 0.85f));
        parts.Shape(Tapered(0.155f, 0.15f, 0.16f, TrunkSides), CharacterPalette.Legs[look.LegsColor], new Vector3(0f, 0.90f, 0f), Basis.FromScale(new Vector3(1f, 1f, 0.75f)));
        // The hem flares wide and round enough that the thighs stay inside it as they swing.
        parts.Shape(Tapered(0.19f, 0.235f, 0.2f, TrunkSides), torso, new Vector3(0f, 0.86f, 0f), hemShape);
        parts.Shape(Tapered(0.193f, 0.196f, 0.05f, TrunkSides), CharacterPalette.Leather, new Vector3(0f, 0.985f, 0f), hemShape, 0.3f);
        parts.Box(new Vector3(0.055f, 0.045f, 0.02f), CharacterPalette.Brass, new Vector3(0f, 0.985f, 0.168f), null, 0f);
        return parts;
    }

    /// <summary>Chest to waist (wider at the chest), rounded shoulders, collar and neck.</summary>
    private static PartList Chest(CharacterAppearance look)
    {
        var parts = new PartList();
        var torso = CharacterPalette.Torso[look.TorsoColor];
        var flat = Basis.FromScale(new Vector3(1f, 1f, 0.72f));
        parts.Shape(Tapered(0.212f, 0.168f, 0.47f, TrunkSides), torso, new Vector3(0f, 1.225f, 0f), flat);
        parts.Shape(Tapered(0.17f, 0.17f, 0.08f, TrunkSides), torso.Darkened(0.04f), new Vector3(0f, 1.03f, 0f), flat); // waist under the belt
        foreach (int side in new[] { -1, 1 })
            parts.Shape(Ball(0.09f, 8, 6), torso, new Vector3(side * 0.2f, ShoulderHeight - 0.005f, 0f), Basis.FromScale(new Vector3(1f, 0.9f, 0.95f)));
        parts.Shape(Tapered(0.095f, 0.125f, 0.05f, TrunkSides), torso.Darkened(0.14f), new Vector3(0f, 1.465f, 0f), flat, 0.3f); // collar
        parts.Shape(Tapered(0.058f, 0.066f, 0.1f, LimbSides), CharacterPalette.Skin[look.SkinColor], new Vector3(0f, 1.5f, 0f)); // neck
        return parts;
    }

    private static PartList UpperArm(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        float x = side * ShoulderOffset;
        parts.Shape(Tapered(0.072f, 0.06f, ShoulderHeight - ElbowHeight + 0.02f, LimbSides),
            CharacterPalette.Torso[look.TorsoColor], new Vector3(x, (ShoulderHeight + ElbowHeight) / 2f, 0f));
        return parts;
    }

    /// <summary>Elbow, forearm sleeve with a cuff, and a mitten hand with a thumb on the inner, forward side.</summary>
    private static PartList Forearm(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        var sleeve = CharacterPalette.Torso[look.TorsoColor];
        var skin = CharacterPalette.Skin[look.SkinColor];
        float x = side * ShoulderOffset;
        parts.Shape(Ball(0.061f, 8, 5), sleeve.Darkened(0.04f), new Vector3(x, ElbowHeight, 0f));
        parts.Shape(Tapered(0.058f, 0.049f, ElbowHeight - WristHeight, LimbSides), sleeve.Darkened(0.06f), new Vector3(x, (ElbowHeight + WristHeight) / 2f, 0f));
        parts.Shape(Tapered(0.054f, 0.056f, 0.035f, LimbSides), sleeve.Darkened(0.2f), new Vector3(x, WristHeight + 0.02f, 0f), null, 0.3f); // cuff
        parts.Shape(Ball(0.058f, 8, 5, height: 0.13f), skin, new Vector3(x, WristHeight - 0.055f, 0.012f), Basis.FromScale(new Vector3(0.68f, 1f, 1f)));
        parts.Box(new Vector3(0.026f, 0.05f, 0.03f), skin.Darkened(0.05f), new Vector3(x - (side * 0.026f), WristHeight - 0.04f, 0.045f), null, 0.3f);
        return parts;
    }

    private static PartList Thigh(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        parts.Shape(Tapered(0.094f, 0.075f, ThighLength + 0.02f, LimbSides), CharacterPalette.Legs[look.LegsColor],
            new Vector3(side * HipOffset, (HipHeight + KneeHeight) / 2f, 0f));
        return parts;
    }

    /// <summary>Knee, shin and the boot's shaft with a folded cuff.</summary>
    private static PartList Shin(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        var legs = CharacterPalette.Legs[look.LegsColor];
        var boots = CharacterPalette.Feet[look.FeetColor];
        float x = side * HipOffset;
        parts.Shape(Ball(0.073f, 8, 5), legs, new Vector3(x, KneeHeight, 0.005f));
        parts.Shape(Tapered(0.071f, 0.06f, 0.24f, LimbSides), legs, new Vector3(x, 0.38f, 0f));
        parts.Shape(Tapered(0.076f, 0.071f, 0.19f, LimbSides), boots, new Vector3(x, 0.18f, 0f));
        parts.Shape(Tapered(0.083f, 0.08f, 0.035f, LimbSides), boots.Darkened(0.18f), new Vector3(x, 0.275f, 0f), null, 0.3f);
        return parts;
    }

    /// <summary>The boot's foot: upper, a darker toe cap and a sole.</summary>
    private static PartList Foot(CharacterAppearance look, int side)
    {
        var parts = new PartList();
        var boots = CharacterPalette.Feet[look.FeetColor];
        float x = side * HipOffset;
        parts.Box(new Vector3(0.118f, 0.085f, 0.23f), boots, new Vector3(x, 0.055f, 0.035f));
        parts.Box(new Vector3(0.11f, 0.06f, 0.08f), boots.Darkened(0.12f), new Vector3(x, 0.045f, 0.18f), null, 0.5f);
        parts.Box(new Vector3(0.124f, 0.022f, 0.285f), boots.Darkened(0.4f), new Vector3(x, 0.011f, 0.06f), null, 0.3f);
        return parts;
    }

    public static CylinderMesh Tapered(float top, float bottom, float height, int sides = LimbSides) =>
        new() { TopRadius = top, BottomRadius = bottom, Height = height, RadialSegments = sides, Rings = 1 };

    public static SphereMesh Ball(float radius, int segments = 6, int rings = 4, float? height = null) =>
        new() { Radius = radius, Height = height ?? radius * 2f, RadialSegments = segments, Rings = rings };
}
