namespace Ravenscape.Shared.Animation;

/// <summary>One arm, in radians.</summary>
/// <param name="Forward">Swing at the shoulder: positive brings the hand forward and up (π lifts it overhead).</param>
/// <param name="Out">Lift away from the body to the side.</param>
/// <param name="Elbow">Elbow bend, folding the forearm forward; never negative.</param>
public readonly record struct ArmPose(float Forward, float Out, float Elbow)
{
    public static ArmPose Lerp(ArmPose a, ArmPose b, float t) => new(
        a.Forward + ((b.Forward - a.Forward) * t),
        a.Out + ((b.Out - a.Out) * t),
        a.Elbow + ((b.Elbow - a.Elbow) * t));

    public static ArmPose Degrees(float forward, float outward, float elbow) =>
        new(Angles.FromDegrees(forward), Angles.FromDegrees(outward), Angles.FromDegrees(elbow));
}
