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
        ["tool_hatchet_field"] = new Color(0.42f, 0.36f, 0.30f),
        ["tool_pickaxe_field"] = new Color(0.36f, 0.34f, 0.32f),
        ["tool_flint"] = new Color(0.20f, 0.20f, 0.22f),
    };

    private static readonly Color Fallback = new(0.4f, 0.4f, 0.45f);

    public static Color ColorOf(string itemId) => IdentityColors.GetValueOrDefault(itemId, Fallback);
}
