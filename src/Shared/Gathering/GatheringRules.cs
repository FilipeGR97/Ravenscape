namespace Ravenscape.Shared.Gathering;

public static class GatheringRules
{
    /// <summary>
    /// When the current tree or rock runs out, the player keeps going on the nearest node of
    /// the same kind within this many tiles (owner's decision: one click, keeps working).
    /// </summary>
    public const int AutoContinueRadius = 10;

    /// <summary>Skill used for campfires.</summary>
    public const string FiremakingSkillId = "survival";
}
