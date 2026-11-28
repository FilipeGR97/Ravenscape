namespace Ravenscape.Shared.Protocol.Commands;

/// <summary>The player used the log in this inventory slot: light a campfire where they stand.</summary>
public sealed record LightFireCommand(int InventorySlot) : ClientCommand;
