namespace Ravenscape.Server.Persistence;

/// <summary>Skills, inventory and tool bag as stored in the save.</summary>
public sealed record CharacterSaveData(
    IReadOnlyDictionary<string, long> SkillXp,
    IReadOnlyList<SavedInventorySlot> Inventory,
    IReadOnlyList<string> Tools);
