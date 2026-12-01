namespace Ravenscape.Shared.Animation;

/// <summary>
/// How a way of moving steps (walk, run, sidestep, backwards).
/// </summary>
/// <param name="Stride">Metres the body travels in one full cycle (two steps).</param>
/// <param name="Stance">Share of the cycle each foot spends planted on the ground. Under one half, both feet leave the ground (a run).</param>
/// <param name="StepHeight">How high the foot lifts mid-swing, in metres.</param>
/// <param name="Reach">Share of the leg's length a planted leg may stretch to: lower keeps the knees softer.</param>
/// <param name="PushOff">How far the toes tilt down as the heel leaves the ground (radians).</param>
/// <param name="HeelStrike">How far the toes are up as the heel lands (radians).</param>
/// <param name="Spread">How far each foot lands from the middle, sideways (metres).</param>
public sealed record Gait(float Stride, float Stance, float StepHeight, float Reach, float PushOff, float HeelStrike, float Spread)
{
    /// <summary>
    /// Stepping sideways is step-together: the leading foot opens out, the other closes in behind it.
    /// The feet stand wide and the steps are short, so they never cross (each foot is about 12 cm
    /// wide: the closest the ankles come is twice the spread minus half the stride).
    /// </summary>
    public const float SidewaysSpread = 0.21f;

    public static Gait Walk { get; } = new(1.2f, 0.56f, 0.07f, 0.985f, Angles.FromDegrees(24f), Angles.FromDegrees(10f), 0.115f);

    public static Gait Run { get; } = new(2.3f, 0.36f, 0.2f, 0.955f, Angles.FromDegrees(30f), Angles.FromDegrees(6f), 0.11f);

    public static Gait Backwards { get; } = new(1.0f, 0.62f, 0.06f, 0.985f, Angles.FromDegrees(8f), Angles.FromDegrees(4f), 0.125f);

    public static Gait RunningBackwards { get; } = new(1.6f, 0.5f, 0.1f, 0.97f, Angles.FromDegrees(8f), Angles.FromDegrees(4f), 0.125f);

    public static Gait Sidestep { get; } = new(0.55f, 0.5f, 0.06f, 0.985f, Angles.FromDegrees(4f), Angles.FromDegrees(2f), SidewaysSpread);

    public static Gait RunningSidestep { get; } = new(0.7f, 0.5f, 0.09f, 0.97f, Angles.FromDegrees(6f), Angles.FromDegrees(2f), SidewaysSpread + 0.03f);
}
