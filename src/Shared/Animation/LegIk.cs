namespace Ravenscape.Shared.Animation;

/// <summary>
/// Two-bone leg inverse kinematics: the hip, knee and ankle angles that put the ankle on a target
/// point. This is what keeps a planted foot still on the ground while the body walks over it.
/// Points are in the hips' frame: X to the character's left, Y up, Z forward, metres from the
/// ground under the hips' centre.
/// </summary>
public static class LegIk
{
    private const float Epsilon = 0.0001f;

    /// <param name="side">+1 for the left leg, −1 for the right.</param>
    /// <param name="hipsHeight">Height of the hips' centre (the rest height is <see cref="BodyProportions.HipHeight"/>).</param>
    public static LegPose Solve(float side, float hipsHeight, float ankleX, float ankleY, float ankleZ)
    {
        const float l1 = BodyProportions.ThighLength, l2 = BodyProportions.ShinLength;
        float dx = ankleX - (side * BodyProportions.HipOffset);
        float dy = ankleY - hipsHeight;
        float outward = MathF.Atan2(side * dx, -dy);
        float reachDown = MathF.Sqrt((dx * dx) + (dy * dy));
        float distance = Math.Clamp(MathF.Sqrt((reachDown * reachDown) + (ankleZ * ankleZ)), Epsilon, l1 + l2 - Epsilon);

        float toAnkle = MathF.Atan2(ankleZ, reachDown);
        float atHip = MathF.Acos(Math.Clamp(((l1 * l1) + (distance * distance) - (l2 * l2)) / (2f * l1 * distance), -1f, 1f));
        float atKnee = MathF.Acos(Math.Clamp(((l1 * l1) + (l2 * l2) - (distance * distance)) / (2f * l1 * l2), -1f, 1f));
        // The knee folds backwards, so the thigh leans forward of the hip-to-ankle line.
        return new LegPose(toAnkle + atHip, outward, MathF.PI - atKnee, 0f);
    }

    /// <summary>Where <paramref name="leg"/> puts the ankle, relative to its hip joint (forward kinematics).</summary>
    public static (float X, float Y, float Z) AnkleFromHip(LegPose leg, float side)
    {
        float down = (BodyProportions.ThighLength * MathF.Cos(leg.Forward)) + (BodyProportions.ShinLength * MathF.Cos(leg.Forward - leg.Knee));
        float forward = (BodyProportions.ThighLength * MathF.Sin(leg.Forward)) + (BodyProportions.ShinLength * MathF.Sin(leg.Forward - leg.Knee));
        return (side * down * MathF.Sin(leg.Out), -down * MathF.Cos(leg.Out), forward);
    }
}
