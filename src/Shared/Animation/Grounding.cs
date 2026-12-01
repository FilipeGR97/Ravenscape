namespace Ravenscape.Shared.Animation;

/// <summary>
/// Keeps the body on the ground: from the leg angles, how much the hips must drop (or rise) so the
/// lowest point of a sole (heel or toe, following the foot's tilt) stands on the ground, or a
/// kneeling knee rests on it. Feet never sink or float, whatever the animation does.
/// </summary>
public static class Grounding
{
    /// <summary>Hips offset from their rest height for <paramref name="pose"/>, its own lift included.</summary>
    public static float HipsOffset(BodyPose pose) => pose.HipsLift - Clearance(pose);

    /// <summary>How high the lowest contact point floats with the hips at rest height (negative: below ground).</summary>
    public static float Clearance(BodyPose pose) => MathF.Min(
        MathF.Min(SoleHeight(pose.LeftLeg, 0f), SoleHeight(pose.RightLeg, 0f)),
        MathF.Min(KneeHeight(pose.LeftLeg, 0f) - BodyProportions.KneeRadius, KneeHeight(pose.RightLeg, 0f) - BodyProportions.KneeRadius));

    public static float KneeHeight(LegPose leg, float hipsOffset) =>
        BodyProportions.HipHeight + hipsOffset - (BodyProportions.ThighLength * MathF.Cos(leg.Forward) * MathF.Cos(leg.Out));

    /// <summary>The shin hangs from the knee at the thigh's swing minus the knee bend.</summary>
    public static float AnkleHeight(LegPose leg, float hipsOffset) =>
        KneeHeight(leg, hipsOffset) - (BodyProportions.ShinLength * MathF.Cos(leg.Forward - leg.Knee) * MathF.Cos(leg.Out));

    /// <summary>Height of the lowest point of the sole: the heel when the toes are up, the toes when they point down.</summary>
    public static float SoleHeight(LegPose leg, float hipsOffset) =>
        AnkleHeight(leg, hipsOffset) - AnkleAboveSole(ToeLift(leg));

    /// <summary>The foot's tilt against the ground: positive with the toes up.</summary>
    public static float ToeLift(LegPose leg) => leg.Foot - leg.Knee + leg.Forward;

    /// <summary>How high the ankle sits over the sole's lowest point for a foot tilted by <paramref name="toeLift"/>.</summary>
    public static float AnkleAboveSole(float toeLift)
    {
        float lever = toeLift >= 0f ? BodyProportions.HeelBehindAnkle : BodyProportions.ToeAheadOfAnkle;
        return (BodyProportions.AnkleHeight * MathF.Cos(toeLift)) + (lever * MathF.Abs(MathF.Sin(toeLift)));
    }
}
