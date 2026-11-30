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
    public const string ItemDropped = "item_dropped";
    public const string RunEnergyDepleted = "run_energy_depleted";

    /// <summary>Per-skill gathering texts: "{skillId}_start", "{skillId}_success", "{skillId}_depleted".</summary>
    public static string GatherStart(string skillId) => $"{skillId}_start";

    public static string GatherSuccess(string skillId) => $"{skillId}_success";

    public static string GatherDepleted(string skillId) => $"{skillId}_depleted";

    // Client-side texts: action under the mouse, fire, interface.
    public const string ActionWalk = "action_walk";
    public const string ActionChop = "action_chop";
    public const string ActionMine = "action_mine";
    public const string ActionOpenDoor = "action_open_door";
    public const string ActionCloseDoor = "action_close_door";
    public const string TabInventory = "ui_tab_inventory";
    public const string TabSkills = "ui_tab_skills";
    public const string ToolBag = "ui_tool_bag";
    public const string SkillProgress = "ui_skill_progress";
    public const string SkillMax = "ui_skill_max";
    public const string LevelsFooter = "ui_levels_footer";
    public const string LevelBanner = "ui_level_banner";
    public const string SaveFailedTitle = "ui_save_failed_title";
    public const string SaveFailedOnExit = "ui_save_failed_on_exit";
    public const string FireName = "fire_name";
    public const string FireExamine = "fire_examine";
    public const string RunOrbTooltip = "ui_run_orb";
    public const string RunOn = "ui_run_on";
    public const string RunOff = "ui_run_off";
    public const string CompassTooltip = "ui_compass";
    public const string GraphicsChanged = "ui_graphics_changed";

    /// <summary>
    /// "ui_graphics_low", "ui_graphics_medium", "ui_graphics_high": the preset names. Must list every
    /// id of the client's GraphicsSettings.All, so each preset has its text checked at load.
    /// </summary>
    public static string GraphicsPreset(string preset) => $"ui_graphics_{preset}";

    public static IReadOnlyList<string> GraphicsPresetNames { get; } = new[] { "low", "medium", "high" };

    /// <summary>"rejected_too_far" for TooFar, and so on for every <see cref="Protocol.ActionRejection"/>.</summary>
    public static string Rejected(Protocol.ActionRejection reason) =>
        "rejected_" + string.Concat(reason.ToString().Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));

    public static IReadOnlyList<string> Fixed { get; } =
        new[]
        {
            LevelTooLow, InventoryFull, MissingTool, LevelUp, CannotLightHere, FireLit, FireStart, ItemDropped, RunEnergyDepleted,
            ActionWalk, ActionChop, ActionMine, ActionOpenDoor, ActionCloseDoor, FireName, FireExamine,
            TabInventory, TabSkills, ToolBag, SkillProgress, SkillMax, LevelsFooter, LevelBanner, SaveFailedTitle, SaveFailedOnExit,
            RunOrbTooltip, RunOn, RunOff, CompassTooltip, GraphicsChanged,
        }
        .Concat(Enum.GetValues<Protocol.ActionRejection>().Select(Rejected))
        .Concat(GraphicsPresetNames.Select(GraphicsPreset))
        .ToArray();
}
