namespace Ravenscape.Shared.Text;

/// <summary>Message keys the simulation sends. Every one must exist in data/skills/messages.json (checked at load).</summary>
public static class GameTextKeys
{
    public const string LevelTooLow = "level_too_low";
    public const string InventoryFull = "inventory_full";
    public const string MissingTool = "missing_tool";
    public const string LevelUp = "level_up";
    public const string CannotLightHere = "cannot_light_here";
    public const string FireLit = "fire_lit";
    public const string FireStart = "fire_start";

    /// <summary>Per-skill gathering texts: "{skillId}_start", "{skillId}_success", "{skillId}_depleted".</summary>
    public static string GatherStart(string skillId) => $"{skillId}_start";

    public static string GatherSuccess(string skillId) => $"{skillId}_success";

    public static string GatherDepleted(string skillId) => $"{skillId}_depleted";

    public static IReadOnlyList<string> Fixed { get; } =
        new[] { LevelTooLow, InventoryFull, MissingTool, LevelUp, CannotLightHere, FireLit, FireStart };
}
