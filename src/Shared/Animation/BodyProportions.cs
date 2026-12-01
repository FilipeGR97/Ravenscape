namespace Ravenscape.Shared.Animation;

/// <summary>
/// Joint heights of the 1.8 m figure in its rest pose, in metres from the ground, standing on the
/// origin and facing +Z. The client builds the skeleton from these and the pose maths keeps feet on
/// the ground with them, so both always agree.
/// </summary>
public static class BodyProportions
{
    public const float HipHeight = 0.92f;
    public const float HipOffset = 0.10f;
    public const float KneeHeight = 0.50f;
    public const float AnkleHeight = 0.09f;

    /// <summary>The spine bends here: the chest leans and twists over the hips.</summary>
    public const float WaistHeight = 1.02f;

    public const float NeckHeight = 1.50f;
    public const float ShoulderHeight = 1.40f;
    public const float ShoulderOffset = 0.22f;
    public const float ElbowHeight = 1.11f;
    public const float WristHeight = 0.84f;

    /// <summary>The sole's ends: a foot rolls over its toes when it pushes off and lands on its heel.</summary>
    public const float ToeAheadOfAnkle = 0.19f;
    public const float HeelBehindAnkle = 0.08f;

    /// <summary>How far the kneecap sticks out: a kneeling knee rests this high.</summary>
    public const float KneeRadius = 0.065f;

    public const float ThighLength = HipHeight - KneeHeight;
    public const float ShinLength = KneeHeight - AnkleHeight;
}
