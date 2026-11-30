using Godot;

namespace Ravenscape.Client.UI;

/// <summary>What a hit splat shows (art bible, section 8). The shape differs too, never only the colour.</summary>
public enum HitSplatKind
{
    /// <summary>Red, jagged burst.</summary>
    Damage,

    /// <summary>Blue shield with a zero.</summary>
    Block,

    /// <summary>Green rounded drop.</summary>
    Heal,
}

/// <summary>
/// One hit splat: a shape with the number on it. Drawn in code (UI skin v1). Combat arrives in
/// Patch 4; <see cref="HitSplatLayer"/> already pools them, as the art bible asks.
/// </summary>
public partial class HitSplat : Control
{
    public const float Diameter = 34f;

    private static readonly Color Outline = new(0.05f, 0.04f, 0.04f);
    private static readonly Color DamageColor = new(0.72f, 0.12f, 0.10f);
    private static readonly Color BlockColor = new(0.20f, 0.36f, 0.68f);
    private static readonly Color HealColor = new(0.22f, 0.58f, 0.24f);

    private HitSplatKind _kind;
    private int _amount;

    public HitSplat()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Size = new Vector2(Diameter, Diameter);
        PivotOffset = Size / 2f;
    }

    public void Show(HitSplatKind kind, int amount)
    {
        _kind = kind;
        _amount = kind == HitSplatKind.Block ? 0 : amount;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var center = Size / 2f;
        float r = Diameter / 2f;
        var points = _kind switch
        {
            HitSplatKind.Damage => Burst(center, r),
            HitSplatKind.Block => Shield(center, r),
            _ => Drop(center, r),
        };
        var fill = _kind switch
        {
            HitSplatKind.Damage => DamageColor,
            HitSplatKind.Block => BlockColor,
            _ => HealColor,
        };

        DrawColoredPolygon(points, Outline);
        DrawColoredPolygon(points.Select(p => center + ((p - center) * 0.86f)).ToArray(), fill);
        // Light from the top-left, like the icons.
        DrawColoredPolygon(points.Select(p => center + ((p - center) * 0.5f) + new Vector2(-3f, -4f)).ToArray(), fill.Lightened(0.18f));

        string text = _amount.ToString();
        var font = ThemeDB.FallbackFont;
        const int fontSize = 16;
        var size = font.GetStringSize(text, HorizontalAlignment.Left, -1, fontSize);
        var at = new Vector2(center.X - (size.X / 2f), center.Y + (size.Y / 3f));
        DrawStringOutline(font, at, text, HorizontalAlignment.Left, -1, fontSize, 5, Outline);
        DrawString(font, at, text, HorizontalAlignment.Left, -1, fontSize, Colors.White);
    }

    private static Vector2[] Burst(Vector2 center, float r) =>
        Enumerable.Range(0, 14)
            .Select(i => center + (Vector2.Up.Rotated(i * Mathf.Tau / 14f) * (i % 2 == 0 ? r : r * 0.7f)))
            .ToArray();

    private static Vector2[] Shield(Vector2 center, float r) => new[]
    {
        center + new Vector2(-r * 0.85f, -r * 0.8f),
        center + new Vector2(0f, -r * 0.95f),
        center + new Vector2(r * 0.85f, -r * 0.8f),
        center + new Vector2(r * 0.8f, r * 0.1f),
        center + new Vector2(0f, r),
        center + new Vector2(-r * 0.8f, r * 0.1f),
    };

    private static Vector2[] Drop(Vector2 center, float r) =>
        Enumerable.Range(0, 16)
            .Select(i =>
            {
                float angle = i * Mathf.Tau / 16f;
                // A drop: round below, drawn to a point at the top.
                float reach = r * (0.82f + (0.18f * Mathf.Max(0f, -Mathf.Cos(angle))));
                var offset = Vector2.Down.Rotated(angle) * reach;
                return center + new Vector2(offset.X * (offset.Y < 0 ? 1f + (offset.Y / r * 0.5f) : 1f), offset.Y);
            })
            .ToArray();
}
