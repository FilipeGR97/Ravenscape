namespace Ravenscape.Shared.Animation;

/// <summary>One key of an action: a pose and how long the move to the next key takes.</summary>
public readonly record struct PoseKey(BodyPose Pose, float Seconds);
