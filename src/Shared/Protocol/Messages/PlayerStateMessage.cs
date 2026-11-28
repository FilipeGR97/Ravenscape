using Ravenscape.Shared.Items;

namespace Ravenscape.Shared.Protocol.Messages;

/// <summary>The local player's skills, inventory and tool bag. Sent at start and whenever any of them changes.</summary>
/// <param name="SkillXp">Total XP per skill id. The client derives levels with the shared XP table.</param>
/// <param name="Inventory">Exactly <see cref="InventoryRules.SlotCount"/> entries; null means an empty slot.</param>
public sealed record PlayerStateMessage(
    IReadOnlyDictionary<string, long> SkillXp,
    IReadOnlyList<ItemStack?> Inventory,
    IReadOnlyList<string> Tools) : ServerMessage;
