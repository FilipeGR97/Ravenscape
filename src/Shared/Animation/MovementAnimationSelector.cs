using Ravenscape.Shared.Rules;

namespace Ravenscape.Shared.Animation;

/// <summary>
/// Picks the movement animation from how the body faces, where the step goes and how fast
/// (docs/REFERENCIA_ANIMACAO.md, A3). A step within 45° of the facing is forward, up to 135° is
/// sideways, beyond that is backwards; fast enough is a run; standing while turning plays a turn.
/// </summary>
public static class MovementAnimationSelector
{
    /// <summary>Walking covers one tile (one metre) per tick.</summary>
    public static float WalkSpeed { get; } = 1f / (float)TickRules.TickDuration.TotalSeconds;

    /// <summary>
    /// Speed (as a share of walking) from which the run plays. A diagonal walk is 1.41: it must stay
    /// a walk even when catching up a little.
    /// </summary>
    public const float RunSpeedFactor = 1.6f;

    public static float ForwardArc { get; } = Angles.FromDegrees(45f);

    public static float SideArc { get; } = Angles.FromDegrees(135f);

    /// <summary>Turning slower than this (radians per second) while standing still reads as standing.</summary>
    public static float TurnInPlaceRate { get; } = Angles.FromDegrees(30f);

    private const float StandingSpeed = 0.05f;

    /// <param name="bodyYaw">Where the body faces.</param>
    /// <param name="heading">Where the current step goes; null when not moving.</param>
    /// <param name="speed">Metres per second.</param>
    /// <param name="yawRate">How fast the body turns, radians per second (positive is to the left).</param>
    public static MovementAnimation Select(float bodyYaw, float? heading, float speed, float yawRate)
    {
        if (heading is not { } step || speed < StandingSpeed)
        {
            if (MathF.Abs(yawRate) < TurnInPlaceRate)
                return MovementAnimation.Idle;
            return yawRate > 0f ? MovementAnimation.TurnLeft : MovementAnimation.TurnRight;
        }

        bool run = speed >= WalkSpeed * RunSpeedFactor;
        float relative = Angles.Wrap(step - bodyYaw);
        float size = MathF.Abs(relative);
        if (size <= ForwardArc)
            return run ? MovementAnimation.Run : MovementAnimation.Walk;
        if (size < SideArc)
        {
            if (relative > 0f)
                return run ? MovementAnimation.RunLeft : MovementAnimation.WalkLeft;
            return run ? MovementAnimation.RunRight : MovementAnimation.WalkRight;
        }

        return run ? MovementAnimation.RunBack : MovementAnimation.WalkBack;
    }
}
