namespace Ravenscape.Shared.Animation;

/// <summary>
/// Stepping poses with planted feet. Each foot follows a path on the ground: while planted it stays
/// exactly where it landed as the body passes over it (it moves back relative to the body at the
/// body's own speed), then it rolls off its toes, swings forward in an arc and lands on its heel.
/// The legs reach their feet by inverse kinematics (<see cref="LegIk"/>) and the hips settle as low
/// as the planted feet need, which gives the natural bob. Phase 0 is the left heel landing.
/// </summary>
public static class GaitPoses
{
    public static GaitStyle WalkStyle { get; } = new(22f, 5f, 16f, 4f, 2f, 5f, 9f);

    public static GaitStyle RunStyle { get; } = new(34f, 8f, 85f, 11f, -5f, 7f, 13f);

    public static GaitStyle CarefulStyle { get; } = new(8f, 10f, 20f, 2f, 3f, 0f, 0f);

    /// <summary>How far the hips may turn ahead of the chest towards a slanted step, as people do mid-turn.</summary>
    public static float HipsLead { get; } = Angles.FromDegrees(45f);

    /// <summary>
    /// Room kept between the ankles when a step has a sideways part: a foot is about 12 cm wide and
    /// the hips' own swing turns the feet a little more.
    /// </summary>
    private const float AnkleClearance = 0.08f;

    /// <param name="phase">Cycle phase in radians (one cycle is two steps).</param>
    /// <param name="direction">Direction of travel relative to the body: 0 forward, π back, +π/2 to the left.</param>
    public static BodyPose Sample(Gait gait, GaitStyle style, float phase, float direction)
    {
        float cycle = Fraction(phase / MathF.Tau);

        // A walk or run at a slant (rounding a corner) turns the hips towards the step, up to
        // HipsLead, and the chest twists back to keep facing ahead. Sidesteps keep the hips square.
        bool forwardGait = gait.Spread < Gait.SidewaysSpread;
        float fromAxis = MathF.Abs(direction) <= MathF.PI / 2f ? direction : Angles.Wrap(direction - MathF.PI);
        float lead = forwardGait ? Math.Clamp(fromAxis, -HipsLead, HipsLead) : 0f;

        // Whatever part of the step still goes sideways for the hips widens the stance just enough
        // that the feet cannot meet.
        float half = gait.Stride * gait.Stance / 2f;
        float sideways = half * MathF.Abs(MathF.Sin(direction - lead));
        float spread = MathF.Max(gait.Spread, sideways + AnkleClearance);
        var left = FootTarget(gait, 1f, cycle, direction, spread, lead);
        var right = FootTarget(gait, -1f, Fraction(cycle + 0.5f), direction, spread, lead);

        float twist = lead + (Angles.FromDegrees(style.HipsTwist) * -MathF.Cos(phase) * MathF.Cos(direction));
        float hips = MathF.Min(BodyProportions.HipHeight, MathF.Min(HipsCeiling(gait, 1f, left, twist), HipsCeiling(gait, -1f, right, twist)));
        var leftLeg = Leg(1f, hips, left, twist);
        var rightLeg = Leg(-1f, hips, right, twist);

        // Arms swing against the legs: the left arm comes forward as the left foot goes back.
        float swing = style.ArmSwing * -MathF.Cos(phase) * MathF.Cos(direction);
        var pose = BodyPose.Degrees(
            spineLean: style.Lean,
            spineTwist: style.ChestTwist * MathF.Cos(phase) * MathF.Cos(direction),
            headNod: style.HeadNod,
            leftArm: ArmPose.Degrees(swing, style.ArmOut, style.Elbow + (10f * MathF.Max(0f, swing / MathF.Max(style.ArmSwing, 1f)))),
            rightArm: ArmPose.Degrees(-swing, style.ArmOut, style.Elbow + (10f * MathF.Max(0f, -swing / MathF.Max(style.ArmSwing, 1f)))),
            leftLeg: leftLeg,
            rightLeg: rightLeg);
        pose = pose with { HipsTwist = twist, SpineTwist = pose.SpineTwist - lead };

        // Hips sit exactly at the height the feet were solved for (Grounding reads it back).
        return pose with { HipsLift = hips - BodyProportions.HipHeight + Grounding.Clearance(pose) };
    }

    private readonly record struct Foot(float X, float Y, float Z, float ToeLift);

    /// <param name="cycle">This foot's own place in the cycle, 0 to 1; 0 is its heel landing.</param>
    /// <param name="lead">How far the hips turned towards the step: the feet stand either side of the hips.</param>
    private static Foot FootTarget(Gait gait, float side, float cycle, float direction, float spread, float lead)
    {
        float half = gait.Stride * gait.Stance / 2f;
        float along, lift, toe;
        if (cycle < gait.Stance)
        {
            float t = cycle / gait.Stance;
            along = half - (gait.Stride * cycle); // Planted: slides back under the body exactly as fast as the body moves.
            lift = 0f;
            toe = t < 0.2f ? Lerp(gait.HeelStrike, 0f, SmoothStep(t / 0.2f))
                : t > 0.7f ? -gait.PushOff * SmoothStep((t - 0.7f) / 0.3f)
                : 0f;
        }
        else
        {
            float t = (cycle - gait.Stance) / (1f - gait.Stance);
            along = -half + (2f * half * SmoothStep(t));
            lift = gait.StepHeight * MathF.Sin(MathF.PI * t);
            toe = t < 0.4f ? Lerp(-gait.PushOff, 0f, SmoothStep(t / 0.4f)) : Lerp(0f, gait.HeelStrike, SmoothStep((t - 0.4f) / 0.6f));
        }

        // Rolling over the toes (or landing on the heel) carries the ankle round the contact point.
        float roll = toe < 0f
            ? (BodyProportions.ToeAheadOfAnkle * (1f - MathF.Cos(toe))) - (BodyProportions.AnkleHeight * MathF.Sin(toe))
            : (BodyProportions.HeelBehindAnkle * (MathF.Cos(toe) - 1f)) - (BodyProportions.AnkleHeight * MathF.Sin(toe));
        // The roll happens along the foot, which points where the hips point.
        return new Foot(
            (side * spread * MathF.Cos(lead)) + (along * MathF.Sin(direction)) + (roll * MathF.Sin(lead)),
            Grounding.AnkleAboveSole(toe) + lift,
            (-side * spread * MathF.Sin(lead)) + (along * MathF.Cos(direction)) + (roll * MathF.Cos(lead)),
            toe);
    }

    /// <summary>The highest the hips can be with this foot still reached by a leg stretched to the gait's reach.</summary>
    private static float HipsCeiling(Gait gait, float side, Foot foot, float twist)
    {
        var (x, z) = IntoHips(foot.X, foot.Z, twist);
        float maxReach = gait.Reach * (BodyProportions.ThighLength + BodyProportions.ShinLength);
        float dx = x - (side * BodyProportions.HipOffset);
        float level = (maxReach * maxReach) - (dx * dx) - (z * z);
        return foot.Y + MathF.Sqrt(MathF.Max(level, 0f));
    }

    private static LegPose Leg(float side, float hips, Foot foot, float twist)
    {
        var (x, z) = IntoHips(foot.X, foot.Z, twist);
        var leg = LegIk.Solve(side, hips, x, foot.Y, z);
        return leg.WithLevelFoot(foot.ToeLift);
    }

    /// <summary>Foot targets are on the ground; the legs hang from the twisted hips, so turn the target into their frame.</summary>
    private static (float X, float Z) IntoHips(float x, float z, float twist)
    {
        float c = MathF.Cos(twist), s = MathF.Sin(twist);
        return ((x * c) - (z * s), (x * s) + (z * c));
    }

    private static float Fraction(float value) => value - MathF.Floor(value);

    private static float Lerp(float a, float b, float t) => a + ((b - a) * t);

    private static float SmoothStep(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - (2f * t));
    }
}
