namespace Ravenscape.Shared.Animation;

/// <summary>
/// A whole-body pose: every joint of the character skeleton, in radians. Yaw-like angles (twist,
/// turn) are positive to the character's left; leans and nods are positive forward. The hips' height
/// is not stored: <see cref="Grounding"/> works it out so the feet (or a kneeling knee) touch the
/// ground, and <see cref="HipsLift"/> only adds to it (a breath, a running leap).
/// </summary>
public readonly record struct BodyPose(
    float HipsLift,
    float HipsTwist,
    float HipsSway,
    float SpineLean,
    float SpineTwist,
    float SpineSide,
    float HeadNod,
    float HeadTurn,
    ArmPose LeftArm,
    ArmPose RightArm,
    LegPose LeftLeg,
    LegPose RightLeg)
{
    public static BodyPose Lerp(BodyPose a, BodyPose b, float t) => Blend(a, b, t, BodyMask.All);

    /// <summary>Moves the parts in <paramref name="mask"/> from <paramref name="a"/> towards <paramref name="b"/>; the rest stays as in <paramref name="a"/>.</summary>
    public static BodyPose Blend(BodyPose a, BodyPose b, float t, BodyMask mask)
    {
        float Mix(float from, float to, BodyMask part) => mask.HasFlag(part) ? from + ((to - from) * t) : from;

        return new BodyPose(
            Mix(a.HipsLift, b.HipsLift, BodyMask.Hips),
            Mix(a.HipsTwist, b.HipsTwist, BodyMask.Hips),
            Mix(a.HipsSway, b.HipsSway, BodyMask.Hips),
            Mix(a.SpineLean, b.SpineLean, BodyMask.Spine),
            Mix(a.SpineTwist, b.SpineTwist, BodyMask.Spine),
            Mix(a.SpineSide, b.SpineSide, BodyMask.Spine),
            Mix(a.HeadNod, b.HeadNod, BodyMask.Head),
            Mix(a.HeadTurn, b.HeadTurn, BodyMask.Head),
            mask.HasFlag(BodyMask.LeftArm) ? ArmPose.Lerp(a.LeftArm, b.LeftArm, t) : a.LeftArm,
            mask.HasFlag(BodyMask.RightArm) ? ArmPose.Lerp(a.RightArm, b.RightArm, t) : a.RightArm,
            mask.HasFlag(BodyMask.Legs) ? LegPose.Lerp(a.LeftLeg, b.LeftLeg, t) : a.LeftLeg,
            mask.HasFlag(BodyMask.Legs) ? LegPose.Lerp(a.RightLeg, b.RightLeg, t) : a.RightLeg);
    }

    /// <summary>Hips, spine and head angles in degrees, arms and legs as given (a shorthand for authoring poses).</summary>
    public static BodyPose Degrees(
        float spineLean, float spineTwist, float headNod, ArmPose leftArm, ArmPose rightArm, LegPose leftLeg, LegPose rightLeg,
        float hipsTwist = 0f, float hipsSway = 0f, float spineSide = 0f, float headTurn = 0f, float hipsLift = 0f) =>
        new(hipsLift, Angles.FromDegrees(hipsTwist), Angles.FromDegrees(hipsSway),
            Angles.FromDegrees(spineLean), Angles.FromDegrees(spineTwist), Angles.FromDegrees(spineSide),
            Angles.FromDegrees(headNod), Angles.FromDegrees(headTurn), leftArm, rightArm, leftLeg, rightLeg);
}
