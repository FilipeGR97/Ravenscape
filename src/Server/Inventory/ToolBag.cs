using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;

namespace Ravenscape.Server.Inventory;

/// <summary>Tools kept apart from the 28 inventory slots. Owning a tool is enough to use it.</summary>
public sealed class ToolBag
{
    private readonly SortedSet<string> _tools = new(StringComparer.Ordinal);

    public IReadOnlyCollection<string> Tools => _tools;

    public bool Add(string toolId) => _tools.Add(toolId);

    public bool Contains(string toolId) => _tools.Contains(toolId);

    /// <summary>The fastest owned tool of that kind the player has the level for, or null.</summary>
    public ItemDefinition? BestUsable(Catalog<ItemDefinition> items, ToolKind kind, int skillLevel) =>
        _tools
            .Select(id => items.TryGet(id, out var item) ? item : null)
            .Where(item => item?.Tool is { } tool && tool.Kind == kind && tool.Level <= skillLevel)
            .OrderBy(item => item!.Tool!.AttemptTicks)
            .ThenByDescending(item => item!.Tool!.Level)
            .FirstOrDefault();
}
