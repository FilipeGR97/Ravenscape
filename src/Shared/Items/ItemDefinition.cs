namespace Ravenscape.Shared.Items;

/// <summary>One item from data/items/items.json. <see cref="Tool"/> is set only for tools.</summary>
public sealed record ItemDefinition(
    string Id,
    string Name,
    string Examine,
    ItemCategory Category,
    bool Stackable,
    ToolInfo? Tool);
