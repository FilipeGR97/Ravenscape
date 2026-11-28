using Godot;

namespace Ravenscape.Client.UI;

/// <summary>Small compass beside the minimap. Its needle points north; clicking it turns the view to face north.</summary>
public partial class Compass : Control
{
    public const float Size2D = 40f;

    private static readonly Color Face = new(0.10f, 0.10f, 0.12f, 0.92f);
    private static readonly Color Rim = new(0.62f, 0.50f, 0.30f);
    private static readonly Color NorthColor = new(0.85f, 0.15f, 0.12f);
    private static readonly Color SouthColor = new(0.90f, 0.88f, 0.82f);

    private Vector2 _north = new(0f, -1f);
    private Font? _font;

    public event Action? Clicked;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(Size2D, Size2D);
        Size = CustomMinimumSize;
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        _font = ThemeDB.FallbackFont;
    }

    public void SetTooltip(string text) => TooltipText = text;

    /// <summary>Points the needle using the view's ground direction (north is -Z in the world).</summary>
    public void SetViewForward(Vector2 forward)
    {
        var right = new Vector2(-forward.Y, forward.X);
        var worldNorth = new Vector2(0f, -1f);
        var needle = new Vector2(worldNorth.Dot(right), -worldNorth.Dot(forward));
        if (needle.IsEqualApprox(_north))
            return;
        _north = needle;
        QueueRedraw();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            Clicked?.Invoke();
            AcceptEvent();
        }
    }

    public override void _Draw()
    {
        var center = Size / 2f;
        float radius = (Size2D / 2f) - 1f;
        DrawCircle(center, radius, Face);
        DrawArc(center, radius, 0f, Mathf.Tau, 48, Rim, 2f, antialiased: true);

        float length = radius * 0.72f;
        var side = new Vector2(-_north.Y, _north.X) * 4f;
        var tip = center + (_north * length);
        var tail = center - (_north * length);
        DrawColoredPolygon(new[] { tip, center + side, center - side }, NorthColor);
        DrawColoredPolygon(new[] { tail, center - side, center + side }, SouthColor);

        if (_font is not null)
        {
            var letter = center + (_north * (radius - 6f)) - new Vector2(4f, -5f);
            DrawString(_font, letter, "N", HorizontalAlignment.Left, -1, 12, SouthColor);
        }
    }
}
