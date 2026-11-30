using Godot;
using Ravenscape.Shared.Items;

namespace Ravenscape.Client.UI;

/// <summary>
/// Base item icons (UI skin v1), drawn in code from the item's category and tool kind with its
/// identity colour: a log, an ore lump, a hatchet, a pickaxe, a flint. Lit from the top-left with a
/// dark outline (art bible, section 8), so they read at 40 px. Real painted icons come through the
/// art pipeline later; the shapes stay the reference for their silhouettes.
/// </summary>
public partial class ItemIcon : Control
{
    private static readonly Color Outline = new(0.04f, 0.04f, 0.05f);
    private static readonly Color Handle = new(0.72f, 0.60f, 0.42f);
    private static readonly Color Leather = new(0.40f, 0.26f, 0.16f);
    private static readonly Color Rock = new(0.46f, 0.45f, 0.42f);

    private ItemDefinition? _item;
    private int _quantity;

    public ItemIcon()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
    }

    public void Show(ItemDefinition? item, int quantity = 1)
    {
        _item = item;
        _quantity = quantity;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_item is null)
            return;

        float side = Mathf.Min(Size.X, Size.Y) * 0.9f;
        var origin = new Vector2((Size.X - side) / 2f, (Size.Y - side) / 2f);
        Vector2 P(float x, float y) => origin + new Vector2(x * side, y * side);
        var color = ItemIcons.ColorOf(_item.Id);

        switch (_item.Category)
        {
            case ItemCategory.Log:
                DrawLog(P, color);
                break;
            case ItemCategory.Ore:
                DrawOre(P, color);
                break;
            case ItemCategory.Tool when _item.Tool?.Kind == ToolKind.Pickaxe:
                DrawPickaxe(P, side, color);
                break;
            case ItemCategory.Tool when _item.Tool?.Kind == ToolKind.Hatchet:
                DrawHatchet(P, side, color);
                break;
            default:
                DrawFlint(P, side, color);
                break;
        }

        if (_quantity > 1)
            DrawCount();
    }

    private void DrawLog(Func<float, float, Vector2> p, Color wood)
    {
        // A thick log lying corner to corner, its cut end towards the top-right showing the rings.
        var bark = wood.Darkened(0.25f);
        Shape(new[] { p(0.06f, 0.64f), p(0.50f, 0.20f), p(0.82f, 0.50f), p(0.38f, 0.94f) }, bark);
        Shape(new[] { p(0.06f, 0.64f), p(0.50f, 0.20f), p(0.60f, 0.30f), p(0.16f, 0.74f) }, bark.Lightened(0.2f), outline: false);
        Shape(new[] { p(0.30f, 0.86f), p(0.74f, 0.42f), p(0.82f, 0.50f), p(0.38f, 0.94f) }, bark.Darkened(0.2f), outline: false);
        float unit = Mathf.Min(Size.X, Size.Y) * 0.9f;
        Shape(Ellipse(p(0.66f, 0.35f), 0.23f * unit, 0.14f * unit, -45f), wood.Lightened(0.35f));
        Shape(Ellipse(p(0.66f, 0.35f), 0.13f * unit, 0.075f * unit, -45f), wood.Lightened(0.15f), outline: false);
        Shape(Ellipse(p(0.66f, 0.35f), 0.04f * unit, 0.025f * unit, -45f), wood.Darkened(0.1f), outline: false);
    }

    private void DrawOre(Func<float, float, Vector2> p, Color ore)
    {
        var lump = new[] { p(0.20f, 0.55f), p(0.32f, 0.28f), p(0.58f, 0.20f), p(0.80f, 0.36f), p(0.84f, 0.62f), p(0.62f, 0.82f), p(0.32f, 0.80f) };
        Shape(lump, Rock);
        Shape(new[] { p(0.62f, 0.82f), p(0.84f, 0.62f), p(0.80f, 0.36f), p(0.70f, 0.60f), p(0.50f, 0.74f) }, Rock.Darkened(0.25f), outline: false);
        Shape(new[] { p(0.34f, 0.38f), p(0.48f, 0.30f), p(0.52f, 0.44f), p(0.40f, 0.50f) }, ore);
        Shape(new[] { p(0.58f, 0.50f), p(0.70f, 0.46f), p(0.68f, 0.60f) }, ore.Darkened(0.1f));
        Shape(new[] { p(0.30f, 0.62f), p(0.40f, 0.60f), p(0.38f, 0.70f) }, ore.Lightened(0.1f));
    }

    private void DrawHatchet(Func<float, float, Vector2> p, float side, Color iron)
    {
        Stick(p(0.30f, 0.88f), p(0.60f, 0.16f), side * 0.075f, Handle);
        Stick(p(0.33f, 0.80f), p(0.38f, 0.68f), side * 0.09f, Leather);
        Shape(new[] { p(0.50f, 0.16f), p(0.80f, 0.08f), p(0.90f, 0.40f), p(0.66f, 0.34f), p(0.54f, 0.30f) }, iron.Lightened(0.15f));
        Shape(new[] { p(0.80f, 0.08f), p(0.90f, 0.40f), p(0.84f, 0.38f), p(0.76f, 0.12f) }, iron.Lightened(0.45f), outline: false); // edge
    }

    private void DrawPickaxe(Func<float, float, Vector2> p, float side, Color iron)
    {
        Stick(p(0.26f, 0.88f), p(0.56f, 0.18f), side * 0.075f, Handle);
        Stick(p(0.29f, 0.80f), p(0.34f, 0.68f), side * 0.09f, Leather);
        var head = new[] { p(0.10f, 0.40f), p(0.30f, 0.20f), p(0.56f, 0.12f), p(0.84f, 0.18f), p(0.94f, 0.36f), p(0.80f, 0.28f), p(0.56f, 0.24f), p(0.32f, 0.30f) };
        Shape(head, iron.Lightened(0.15f));
        DrawCircle(p(0.56f, 0.18f), side * 0.055f, Leather.Darkened(0.2f)); // ring
    }

    private void DrawFlint(Func<float, float, Vector2> p, float side, Color stone)
    {
        DrawArc(p(0.62f, 0.38f), side * 0.2f, 0f, Mathf.Tau, 18, Handle.Darkened(0.35f), side * 0.06f);
        Shape(new[] { p(0.18f, 0.62f), p(0.34f, 0.40f), p(0.56f, 0.46f), p(0.62f, 0.70f), p(0.42f, 0.86f), p(0.22f, 0.80f) }, stone.Lightened(0.12f));
        Shape(new[] { p(0.34f, 0.40f), p(0.56f, 0.46f), p(0.44f, 0.56f) }, stone.Lightened(0.4f), outline: false); // chipped face
    }

    private void DrawCount()
    {
        var font = ThemeDB.FallbackFont;
        DrawStringOutline(font, new Vector2(3f, 14f), _quantity.ToString(), HorizontalAlignment.Left, -1, 13, 4, Outline);
        DrawString(font, new Vector2(3f, 14f), _quantity.ToString(), HorizontalAlignment.Left, -1, 13, UiStyle.StackCount);
    }

    private void Shape(Vector2[] points, Color fill, bool outline = true)
    {
        DrawColoredPolygon(points, fill);
        if (outline)
            DrawPolyline(points.Append(points[0]).ToArray(), Outline, 1.5f, true);
    }

    private void Stick(Vector2 from, Vector2 to, float width, Color color)
    {
        DrawLine(from, to, Outline, width + 3f, true);
        DrawLine(from, to, color, width, true);
    }

    private static Vector2[] Ellipse(Vector2 center, float radiusX, float radiusY, float degrees)
    {
        var turn = Mathf.DegToRad(degrees);
        return Enumerable.Range(0, 12)
            .Select(i => new Vector2(Mathf.Cos(i * Mathf.Tau / 12f) * radiusX, Mathf.Sin(i * Mathf.Tau / 12f) * radiusY).Rotated(turn) + center)
            .ToArray();
    }
}
