namespace Ravenscape.Server.Persistence;

/// <summary>Skills, inventory, tool bag and run energy as stored in the save.</summary>
/// <param name="Run">Null in saves made before run energy existed: the character starts rested.</param>
public sealed record CharacterSaveData(
    IReadOnlyDictionary<string, long> SkillXp,
    IReadOnlyList<SavedInventorySlot> Inventory,
    IReadOnlyList<string> Tools,
    SavedRunState? Run = null);
