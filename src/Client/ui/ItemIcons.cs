using Godot;
using Ravenscape.Shared.Items;

namespace Ravenscape.Client.UI;

/// <summary>
/// Placeholder item "icons": a coloured tile with a short label, using each item's identity
/// colour from the catalog. Real 128 px icons come through the art pipeline.
/// </summary>
public static class ItemIcons
{
    private static readonly Dictionary<string, Color> IdentityColors = new(StringComparer.Ordinal)
    {
        ["log_pine"] = new Color(0.45f, 0.36f, 0.26f),
        ["log_ash"] = new Color(0.70f, 0.66f, 0.56f),
        ["log_red_cedar"] = new Color(0.55f, 0.24f, 0.14f),
        ["ore_copper"] = new Color(0.80f, 0.42f, 0.18f),
        ["ore_tin"] = new Color(0.62f, 0.68f, 0.74f),
        ["ore_iron"] = new Color(0.25f, 0.25f, 0.28f),
    };

    private static readonly Color Fallback = new(0.4f, 0.4f, 0.45f);

    public static Color ColorOf(string itemId) => IdentityColors.GetValueOrDefault(itemId, Fallback);

    /// <summary>Short label shown on the tile, e.g. "Pinheiro" for "Tora de pinheiro".</summary>
    public static string ShortName(ItemDefinition item) =>
        item.Category == ItemCategory.Log && item.Name.StartsWith("Tora de ", StringComparison.Ordinal)
            ? Capitalize(item.Name["Tora de ".Length..])
            : item.Name;

    private static string Capitalize(string text) =>
        text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
}
