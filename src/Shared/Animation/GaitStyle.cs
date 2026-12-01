namespace Ravenscape.Shared.Animation;

/// <summary>How the upper body carries itself in a gait, in degrees: arm swing, chest lean and twist.</summary>
public readonly record struct GaitStyle(float ArmSwing, float ArmOut, float Elbow, float Lean, float HeadNod, float HipsTwist, float ChestTwist);
