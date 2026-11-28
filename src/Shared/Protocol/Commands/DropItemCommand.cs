namespace Ravenscape.Shared.Protocol.Commands;

/// <summary>The player drops the whole stack in this inventory slot. Until ground items exist (Patch 4), it is destroyed.</summary>
public sealed record DropItemCommand(int InventorySlot) : ClientCommand;
