namespace Ravenscape.Shared.Items;

public static class InventoryRules
{
    public const int SlotCount = 28;

    /// <summary>Upper bound for one stack, so quantities can never overflow.</summary>
    public const int MaxStack = int.MaxValue / 2;
}
