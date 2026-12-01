namespace Ravenscape.Shared.Animation;

/// <summary>One leg, in radians.</summary>
/// <param name="Forward">Swing at the hip: positive brings the knee forward.</param>
/// <param name="Out">Lift away from the body to the side.</param>
/// <param name="Knee">Knee bend, folding the shin backwards; never negative.</param>
/// <param name="Foot">Ankle: positive lifts the toes.</param>
public readonly record struct LegPose(float Forward, float Out, float Knee, float Foot)
{
    public static LegPose Lerp(LegPose a, LegPose b, float t) => new(
        a.Forward + ((b.Forward - a.Forward) * t),
        a.Out + ((b.Out - a.Out) * t),
        a.Knee + ((b.Knee - a.Knee) * t),
        a.Foot + ((b.Foot - a.Foot) * t));

    public static LegPose Degrees(float forward, float outward, float knee, float foot = 0f) =>
        new(Angles.FromDegrees(forward), Angles.FromDegrees(outward), Angles.FromDegrees(knee), Angles.FromDegrees(foot));

    /// <summary>The same leg with its foot level with the ground, whatever the hip and knee do.</summary>
    public LegPose WithLevelFoot(float toeLift = 0f) => this with { Foot = Knee - Forward + toeLift };
}
