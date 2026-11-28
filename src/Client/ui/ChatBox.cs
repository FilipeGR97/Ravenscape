using Godot;

namespace Ravenscape.Client.UI;

/// <summary>Bottom-left message log: game texts, examine results and refusals. Newest at the bottom.</summary>
public partial class ChatBox : PanelContainer
{
    private const int MaxLines = 9;
    private static readonly Color DefaultColor = new(0.92f, 0.90f, 0.85f);

    private VBoxContainer _lines = null!;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AnchorTop = 1f;
        AnchorBottom = 1f;
        OffsetLeft = 16f;
        OffsetRight = 520f;
        OffsetTop = -250f;
        OffsetBottom = -48f;
        AddThemeStyleboxOverride("panel", UiStyle.Panel(0.55f));

        _lines = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.End, MouseFilter = MouseFilterEnum.Ignore };
        _lines.AddThemeConstantOverride("separation", 2);
        AddChild(_lines);
    }

    public void Add(string text, Color? color = null)
    {
        var label = new Label
        {
            Text = text,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeColorOverride("font_color", color ?? DefaultColor);
        label.AddThemeFontSizeOverride("font_size", 15);
        _lines.AddChild(label);

        while (_lines.GetChildCount() > MaxLines)
        {
            var oldest = _lines.GetChild(0);
            _lines.RemoveChild(oldest);
            oldest.QueueFree();
        }
    }
}
