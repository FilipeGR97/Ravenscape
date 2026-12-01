namespace Ravenscape.Shared.Animation;

/// <summary>
/// Angle helpers for yaw (rotation about the vertical axis). A positive yaw turns the +Z axis
/// towards +X; a character facing +Z has its left side on +X, so a positive yaw change is a turn
/// to the left.
/// </summary>
public static class Angles
{
    public static float FromDegrees(float degrees) => degrees * (MathF.PI / 180f);

    /// <summary>The same angle in the range (−π, π].</summary>
    public static float Wrap(float radians)
    {
        float wrapped = MathF.IEEERemainder(radians, MathF.Tau);
        return wrapped <= -MathF.PI ? wrapped + MathF.Tau : wrapped;
    }

    /// <summary>
    /// Turns <paramref name="current"/> towards <paramref name="target"/> the short way round by at
    /// most <paramref name="maxStep"/>, never overshooting. The body turns at a limited speed
    /// instead of snapping.
    /// </summary>
    public static float StepTowards(float current, float target, float maxStep)
    {
        float difference = Wrap(target - current);
        if (MathF.Abs(difference) <= maxStep)
            return Wrap(target);
        return Wrap(current + (MathF.Sign(difference) * maxStep));
    }
}
