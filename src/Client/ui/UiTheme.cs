using Godot;

namespace Ravenscape.Client.UI;

/// <summary>
/// UI skin v1 as one Godot theme, set on the interface root so every panel, tab, button, tooltip
/// and dialog under it shares the look. Individual widgets only override what is truly theirs.
/// </summary>
public static class UiTheme
{
    private static readonly Color Text = new(0.92f, 0.88f, 0.78f);
    private static readonly Color TextDim = new(0.70f, 0.66f, 0.58f);

    public static Theme Build()
    {
        var theme = new Theme { DefaultFontSize = 15 };

        theme.SetStylebox("panel", "PanelContainer", UiStyle.Panel());
        theme.SetStylebox("panel", "Panel", UiStyle.Panel());
        theme.SetColor("font_color", "Label", Text);
        theme.SetColor("font_outline_color", "Label", UiStyle.IronShadow);
        theme.SetConstant("outline_size", "Label", 4);

        theme.SetStylebox("normal", "Button", UiStyle.Button(UiStyle.Wood));
        theme.SetStylebox("hover", "Button", UiStyle.Button(UiStyle.Wood.Lightened(0.12f)));
        theme.SetStylebox("pressed", "Button", UiStyle.Button(UiStyle.Wood.Darkened(0.25f), raised: false));
        theme.SetStylebox("disabled", "Button", UiStyle.Button(UiStyle.Wood.Darkened(0.4f)));
        theme.SetStylebox("focus", "Button", new StyleBoxEmpty());
        theme.SetColor("font_color", "Button", Text);
        theme.SetColor("font_hover_color", "Button", UiStyle.Highlight);
        theme.SetColor("font_pressed_color", "Button", UiStyle.Highlight);

        // Tabs: the selected one is lit wood joined to the panel; the others sit back in iron.
        theme.SetStylebox("panel", "TabContainer", new StyleBoxEmpty { ContentMarginTop = 8 });
        theme.SetStylebox("tab_selected", "TabContainer", Tab(UiStyle.Wood, UiStyle.Brass));
        theme.SetStylebox("tab_unselected", "TabContainer", Tab(UiStyle.Iron, UiStyle.IronShadow));
        theme.SetStylebox("tab_hovered", "TabContainer", Tab(UiStyle.Iron.Lightened(0.1f), UiStyle.IronLight));
        theme.SetColor("font_selected_color", "TabContainer", UiStyle.Highlight);
        theme.SetColor("font_unselected_color", "TabContainer", TextDim);
        theme.SetColor("font_hovered_color", "TabContainer", Text);

        var tooltip = new UiFrameBox(0.96f) { Wings = false };
        theme.SetStylebox("panel", "TooltipPanel", tooltip);
        theme.SetColor("font_color", "TooltipLabel", UiStyle.Parchment);
        theme.SetFontSize("font_size", "TooltipLabel", 14);

        theme.SetStylebox("panel", "AcceptDialog", UiStyle.Panel(0.97f));
        return theme;
    }

    private static StyleBoxFlat Tab(Color fill, Color line) => new()
    {
        BgColor = fill,
        BorderColor = line,
        BorderWidthBottom = 2,
        CornerRadiusTopLeft = 4,
        CornerRadiusTopRight = 4,
        ContentMarginLeft = 12,
        ContentMarginRight = 12,
        ContentMarginTop = 5,
        ContentMarginBottom = 5,
    };
}
