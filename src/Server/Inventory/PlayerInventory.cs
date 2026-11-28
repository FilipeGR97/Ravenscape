using Ravenscape.Shared.Items;

namespace Ravenscape.Server.Inventory;

/// <summary>
/// The 28-slot inventory. Every change is all-or-nothing: an add that does not fit changes
/// nothing, so items can never be half-added (lost) or added twice (duplicated).
/// </summary>
public sealed class PlayerInventory
{
    private readonly ItemStack?[] _slots = new ItemStack?[InventoryRules.SlotCount];

    public IReadOnlyList<ItemStack?> Slots => _slots;

    public bool IsFull => _slots.All(s => s is not null);

    public int FreeSlots => _slots.Count(s => s is null);

    public int Count(string itemId) => _slots.Where(s => s?.ItemId == itemId).Sum(s => s!.Quantity);

    public ItemStack? At(int slot) => IsValidSlot(slot) ? _slots[slot] : null;

    public bool CanAdd(ItemDefinition item, int quantity)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (quantity < 1)
            return false;
        if (item.Category == ItemCategory.Tool)
            return false; // Tools belong in the tool bag.
        if (item.Stackable)
        {
            var existing = _slots.FirstOrDefault(s => s?.ItemId == item.Id);
            return existing is null
                ? FreeSlots >= 1 && quantity <= InventoryRules.MaxStack
                : (long)existing.Quantity + quantity <= InventoryRules.MaxStack;
        }

        return FreeSlots >= quantity;
    }

    public bool TryAdd(ItemDefinition item, int quantity = 1)
    {
        if (!CanAdd(item, quantity))
            return false;

        if (item.Stackable)
        {
            int index = Array.FindIndex(_slots, s => s?.ItemId == item.Id);
            if (index >= 0)
                _slots[index] = _slots[index]! with { Quantity = _slots[index]!.Quantity + quantity };
            else
                _slots[Array.IndexOf(_slots, null)] = new ItemStack(item.Id, quantity);
            return true;
        }

        for (int added = 0; added < quantity; added++)
            _slots[Array.IndexOf(_slots, null)] = new ItemStack(item.Id, 1);
        return true;
    }

    /// <summary>Removes from one slot, only if it holds that item in at least that amount.</summary>
    public bool TryRemoveFromSlot(int slot, string itemId, int quantity = 1)
    {
        if (!IsValidSlot(slot) || quantity < 1 || _slots[slot] is not { } stack || stack.ItemId != itemId || stack.Quantity < quantity)
            return false;

        _slots[slot] = stack.Quantity == quantity ? null : stack with { Quantity = stack.Quantity - quantity };
        return true;
    }

    /// <summary>First slot holding the item, or -1.</summary>
    public int FindSlot(string itemId) => Array.FindIndex(_slots, s => s?.ItemId == itemId);

    /// <summary>Restores a saved slot. Only used while loading, on an empty inventory.</summary>
    public void Restore(int slot, ItemStack stack)
    {
        ArgumentNullException.ThrowIfNull(stack);
        if (!IsValidSlot(slot))
            throw new ArgumentOutOfRangeException(nameof(slot), slot, "No such inventory slot.");
        if (_slots[slot] is not null)
            throw new InvalidOperationException($"Slot {slot} restored twice.");
        if (stack.Quantity < 1)
            throw new ArgumentOutOfRangeException(nameof(stack), stack.Quantity, "Quantity must be positive.");
        _slots[slot] = stack;
    }

    private static bool IsValidSlot(int slot) => slot is >= 0 and < InventoryRules.SlotCount;
}
