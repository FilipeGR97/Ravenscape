using Ravenscape.Shared.Rules;

namespace Ravenscape.Shared.Animation;

/// <summary>
/// Picks the movement animation from how the body faces, where the step goes and whether the
/// server ran it (docs/REFERENCIA_ANIMACAO.md, A3). A step within 45° of the facing is forward, up
/// to 135° is sideways, beyond that is backwards; standing while turning plays a turn. While the
/// body is still turning towards its step it keeps the forward gait (the feet follow the real
/// direction anyway), so a corner never flickers through a sidestep.
/// </summary>
public static class MovementAnimationSelector
{
    /// <summary>Walking speed in metres per second (one tile is one metre).</summary>
    public static float WalkSpeed { get; } = MovementRules.WalkTilesPerTick / (float)TickRules.TickDuration.TotalSeconds;

    /// <summary>Slower than this (metres per second) is standing.</summary>
    public const float StandingSpeed = 0.05f;

    public static float ForwardArc { get; } = Angles.FromDegrees(45f);

    public static float SideArc { get; } = Angles.FromDegrees(135f);

    /// <summary>Turning slower than this (radians per second) while standing still reads as standing.</summary>
    public static float TurnInPlaceRate { get; } = Angles.FromDegrees(30f);

    /// <param name="bodyYaw">Where the body faces.</param>
    /// <param name="heading">Where the current step goes; null when not moving.</param>
    /// <param name="speed">Metres per second.</param>
    /// <param name="yawRate">How fast the body turns, radians per second (positive is to the left).</param>
    /// <param name="running">
    /// The server ran this step. Speed alone would lie: a walker catching up after a stutter moves
    /// as fast as a runner and must not break into a run.
    /// </param>
    public static MovementAnimation Select(float bodyYaw, float? heading, float speed, float yawRate, bool running)
    {
        if (heading is not { } step || speed < StandingSpeed)
        {
            if (MathF.Abs(yawRate) < TurnInPlaceRate)
                return MovementAnimation.Idle;
            return yawRate > 0f ? MovementAnimation.TurnLeft : MovementAnimation.TurnRight;
        }

        bool run = running;
        float relative = Angles.Wrap(step - bodyYaw);
        float size = MathF.Abs(relative);
        if (size <= ForwardArc || MathF.Abs(yawRate) >= TurnInPlaceRate)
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
