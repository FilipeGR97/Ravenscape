namespace Ravenscape.Shared.Items;

/// <summary>An item and how many of it occupy one inventory slot.</summary>
public sealed record ItemStack(string ItemId, int Quantity);
