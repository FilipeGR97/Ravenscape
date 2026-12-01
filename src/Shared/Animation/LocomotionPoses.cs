namespace Ravenscape.Shared.Animation;

/// <summary>
/// The movement layer's poses. Walking, running, sidestepping and stepping back plant their feet
/// (<see cref="GaitPoses"/>), so the feet never slide; standing breathes and shifts its weight;
/// turning on the spot shuffles the feet. The cycle phase runs from 0 to 2π and follows the
/// distance really moved.
/// </summary>
public static class LocomotionPoses
{
    /// <summary>The standing pose's breathing, weight shift and glance all repeat within this time.</summary>
    public const float IdleLoopSeconds = 21.6f;

    /// <summary>Little steps per second while turning on the spot.</summary>
    public const float TurnSteps = 1.6f;

    /// <summary>Metres travelled per cycle, or 0 for animations that do not travel.</summary>
    public static float StrideOf(MovementAnimation animation) => GaitOf(animation)?.Stride ?? 0f;

    /// <param name="direction">
    /// Where the body really travels, relative to its facing (0 forward, +π/2 to its left). The feet
    /// follow it exactly, so they stay planted on a slant too. Null uses the animation's own
    /// direction (straight ahead for the walk, to the side for a sidestep).
    /// </param>
    public static BodyPose Sample(MovementAnimation animation, float phase, float time, float? direction = null)
    {
        float Along(float own) => direction ?? own;
        float left = MathF.PI / 2f;
        return animation switch
        {
            MovementAnimation.Walk => GaitPoses.Sample(Gait.Walk, GaitPoses.WalkStyle, phase, Along(0f)),
            MovementAnimation.Run => GaitPoses.Sample(Gait.Run, GaitPoses.RunStyle, phase, Along(0f)),
            MovementAnimation.WalkBack => GaitPoses.Sample(Gait.Backwards, GaitPoses.CarefulStyle with { Lean = -3f }, phase, Along(MathF.PI)),
            MovementAnimation.RunBack => GaitPoses.Sample(Gait.RunningBackwards, GaitPoses.CarefulStyle with { Lean = -5f }, phase, Along(MathF.PI)),
            MovementAnimation.WalkLeft => GaitPoses.Sample(Gait.Sidestep, GaitPoses.CarefulStyle, phase, Along(left)),
            MovementAnimation.WalkRight => GaitPoses.Sample(Gait.Sidestep, GaitPoses.CarefulStyle, phase, Along(-left)),
            MovementAnimation.RunLeft => GaitPoses.Sample(Gait.RunningSidestep, GaitPoses.CarefulStyle, phase, Along(left)),
            MovementAnimation.RunRight => GaitPoses.Sample(Gait.RunningSidestep, GaitPoses.CarefulStyle, phase, Along(-left)),
            MovementAnimation.TurnLeft => Turn(phase, side: 1f),
            MovementAnimation.TurnRight => Turn(phase, side: -1f),
            _ => Idle(time),
        };
    }

    private static Gait? GaitOf(MovementAnimation animation) => animation switch
    {
        MovementAnimation.Walk => Gait.Walk,
        MovementAnimation.Run => Gait.Run,
        MovementAnimation.WalkBack => Gait.Backwards,
        MovementAnimation.RunBack => Gait.RunningBackwards,
        MovementAnimation.WalkLeft or MovementAnimation.WalkRight => Gait.Sidestep,
        MovementAnimation.RunLeft or MovementAnimation.RunRight => Gait.RunningSidestep,
        _ => null,
    };

    /// <summary>Standing: slow breathing, a weight shift from leg to leg and a glance around. Never a stiff rest pose.</summary>
    public static BodyPose Idle(float time)
    {
        float breath = MathF.Sin(time * MathF.Tau / 3.6f);
        float shift = MathF.Sin(time * MathF.Tau / 7.2f);
        float glance = MathF.Sin(time * MathF.Tau / 10.8f);
        var arm = ArmPose.Degrees(5f, 10f, 17f + (2f * breath));
        return BodyPose.Degrees(
            spineLean: 2f + breath,
            spineTwist: 0f,
            headNod: 3f + breath,
            leftArm: arm,
            rightArm: arm with { Forward = Angles.FromDegrees(7f) },
            leftLeg: LegPose.Degrees(2f, 3f, 3f + (5f * MathF.Max(0f, shift))).WithLevelFoot(),
            rightLeg: LegPose.Degrees(-1f, 3f, 3f + (5f * MathF.Max(0f, -shift))).WithLevelFoot(),
            hipsSway: 1.5f * shift,
            spineSide: -0.8f * shift,
            headTurn: 6f * glance,
            hipsLift: 0.004f * breath);
    }

    private static BodyPose Turn(float phase, float side)
    {
        float s = MathF.Sin(phase);
        var arm = ArmPose.Degrees(4f, 7f, 14f);
        return BodyPose.Degrees(
            spineLean: 2f,
            spineTwist: 4f * side,
            headNod: 2f,
            leftArm: arm,
            rightArm: arm,
            leftLeg: LegPose.Degrees(3f * s, 4f, 4f + (22f * MathF.Max(0f, s))).WithLevelFoot(),
            rightLeg: LegPose.Degrees(-3f * s, 4f, 4f + (22f * MathF.Max(0f, -s))).WithLevelFoot(),
            hipsTwist: 4f * side,
            headTurn: 14f * side);
    }
}
