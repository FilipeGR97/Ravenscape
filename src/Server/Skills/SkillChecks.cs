using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Server.Core;
using Ravenscape.Server.Players;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Text;

namespace Ravenscape.Server.Skills;

/// <summary>Requirement checks shared by every skill action. Each failure tells the player why.</summary>
public static class SkillChecks
{
    public static bool HasLevel(TickContext context, PlayerCharacter character, string skillId, int required)
    {
        if (character.Skills.LevelOf(skillId) >= required)
            return true;

        string skillName = context.World.Content.Skills.Get(skillId).Name;
        context.Emit(Texts.Make(GameTextKeys.LevelTooLow, ("level", required.ToString()), ("skill", skillName)));
        return false;
    }

    /// <returns>The tool to use, or null after telling the player which tool is missing.</returns>
    public static ItemDefinition? UsableTool(TickContext context, PlayerCharacter character, ToolKind kind, string skillId)
    {
        var items = context.World.Content.Items;
        var tool = character.Tools.BestUsable(items, kind, character.Skills.LevelOf(skillId));
        if (tool is not null)
            return tool;

        // Name the simplest tool of that kind, so the message says what to get.
        string toolName = items.Entries
            .Where(i => i.Tool?.Kind == kind)
            .OrderBy(i => i.Tool!.Level)
            .Select(i => i.Name)
            .FirstOrDefault() ?? kind.ToString();
        context.Emit(Texts.Make(GameTextKeys.MissingTool, ("tool", toolName)));
        return null;
    }

    public static bool HasInventorySpace(TickContext context, PlayerCharacter character, ItemDefinition product)
    {
        if (character.Inventory.CanAdd(product, 1))
            return true;
        context.Emit(GameTextMessage.Of(GameTextKeys.InventoryFull));
        return false;
    }
}
