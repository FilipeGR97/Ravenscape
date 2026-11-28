using Ravenscape.Server.Persistence;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.TestDoubles;

/// <summary>Saves with a prepared character, to start tests with items, tools or levels already in place.</summary>
public static class TestSaves
{
    public static readonly string[] AllTools = { "tool_hatchet_field", "tool_pickaxe_field", "tool_flint" };

    public static InMemorySaveRepository Character(
        TilePosition position,
        string[]? inventory = null,
        string[]? tools = null,
        IReadOnlyDictionary<string, long>? xp = null)
    {
        var slots = (inventory ?? Array.Empty<string>())
            .Select((item, slot) => new SavedInventorySlot(slot, item, 1))
            .ToList();
        var skillXp = xp ?? new Dictionary<string, long> { ["woodcutting"] = 0 };
        var character = new CharacterSaveData(skillXp, slots, tools ?? AllTools);
        return new InMemorySaveRepository(new SaveData(0, DateTimeOffset.UnixEpoch, position, character));
    }

    public static string[] Repeat(string itemId, int count) => Enumerable.Repeat(itemId, count).ToArray();
}
