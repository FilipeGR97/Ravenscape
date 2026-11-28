using Ravenscape.Server.Inventory;
using Ravenscape.Server.Skills;
using Ravenscape.Shared.Skills;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Players;

/// <summary>Everything that belongs to the player beyond position: skills, items, tools, run energy and the current action.</summary>
public sealed class PlayerCharacter
{
    public PlayerCharacter(SkillCatalog skills, RunEnergySettings runEnergy)
    {
        Skills = new PlayerSkills(skills);
        Run = new RunState(runEnergy);
        // A fresh character must reach the client once even before anything changes.
        HasUnsentChanges = true;
    }

    public PlayerSkills Skills { get; }

    public PlayerInventory Inventory { get; } = new();

    public ToolBag Tools { get; } = new();

    public PlayerAction? Action { get; set; }

    /// <summary>Run energy and the run toggle. Tracks its own unsent changes (it changes almost every tick).</summary>
    public RunState Run { get; }

    /// <summary>Set whenever skills, inventory or tools change; the state broadcast sends and clears it.</summary>
    public bool HasUnsentChanges { get; private set; }

    public void MarkChanged() => HasUnsentChanges = true;

    public void MarkSent() => HasUnsentChanges = false;
}
