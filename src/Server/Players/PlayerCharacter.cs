using Ravenscape.Server.Inventory;
using Ravenscape.Server.Skills;
using Ravenscape.Shared.Skills;

namespace Ravenscape.Server.Players;

/// <summary>Everything that belongs to the player beyond position: skills, items, tools and the current action.</summary>
public sealed class PlayerCharacter
{
    public PlayerCharacter(SkillCatalog skills)
    {
        Skills = new PlayerSkills(skills);
        // A fresh character must reach the client once even before anything changes.
        HasUnsentChanges = true;
    }

    public PlayerSkills Skills { get; }

    public PlayerInventory Inventory { get; } = new();

    public ToolBag Tools { get; } = new();

    public PlayerAction? Action { get; set; }

    /// <summary>Set whenever skills, inventory or tools change; the state broadcast sends and clears it.</summary>
    public bool HasUnsentChanges { get; private set; }

    public void MarkChanged() => HasUnsentChanges = true;

    public void MarkSent() => HasUnsentChanges = false;
}
