using Godot;

namespace Ravenscape.Client.UI;

/// <summary>
/// The Ravenscape window frame (art bible, section 8: dark metal with wood, raven details), drawn
/// in code so it scales to any size without a texture: an iron rim lit from the top-left, a thin
/// brass inlay, riveted corner plates and a pair of raven wings on the top edge of large panels.
/// Matte everywhere: nothing on the interface glows.
/// </summary>
public partial class UiFrameBox : StyleBox
{
    private const float Rim = 4f;
    private const float InlayInset = 7f;
    private const float PlateSize = 12f;
    private const float WingsMinWidth = 160f;

    public UiFrameBox() : this(0.92f)
    {
    }

    public UiFrameBox(float alpha)
    {
        Alpha = alpha;
        ContentMarginLeft = 12f;
        ContentMarginRight = 12f;
        ContentMarginTop = 12f;
        ContentMarginBottom = 10f;
    }

    /// <summary>Opacity of the fill (the chat lets the world show through more).</summary>
    public float Alpha { get; set; }

    /// <summary>Hide the wings on small boxes such as tooltips.</summary>
    public bool Wings { get; set; } = true;

    public override void _Draw(Rid canvasItem, Rect2 rect)
    {
        var fill = new Color(UiStyle.RavenBlack, Alpha);
        RenderingServer.CanvasItemAddRect(canvasItem, rect, fill);

        // Iron rim: lit edge on the top-left, shadowed edge on the bottom-right.
        Band(canvasItem, rect, Rim, UiStyle.Iron);
        Line(canvasItem, rect.Position, rect.Position + new Vector2(rect.Size.X, 0f), UiStyle.IronLight);
        Line(canvasItem, rect.Position, rect.Position + new Vector2(0f, rect.Size.Y), UiStyle.IronLight);
        Line(canvasItem, rect.End - new Vector2(0f, 1f), rect.End - new Vector2(rect.Size.X, 1f), UiStyle.IronShadow);
        Line(canvasItem, rect.End - new Vector2(1f, 0f), rect.End - new Vector2(1f, rect.Size.Y), UiStyle.IronShadow);

        // Wooden band and the thin brass inlay inside the rim.
        Band(canvasItem, rect.Grow(-Rim), 2f, new Color(UiStyle.Wood, Mathf.Max(Alpha, 0.6f)));
        Outline(canvasItem, rect.Grow(-InlayInset), new Color(UiStyle.Brass, 0.55f));

        foreach (var corner in Corners(rect))
            Plate(canvasItem, corner);

        if (Wings && rect.Size.X >= WingsMinWidth)
            RavenWings(canvasItem, new Vector2(rect.Position.X + (rect.Size.X / 2f), rect.Position.Y + 2f));
    }

    private static IEnumerable<Vector2> Corners(Rect2 rect)
    {
        float half = PlateSize / 2f;
        yield return rect.Position + new Vector2(half, half);
        yield return new Vector2(rect.End.X - half, rect.Position.Y + half);
        yield return new Vector2(rect.Position.X + half, rect.End.Y - half);
        yield return rect.End - new Vector2(half, half);
    }

    private static void Plate(Rid canvasItem, Vector2 center)
    {
        var plate = new Rect2(center - (Vector2.One * (PlateSize / 2f)), Vector2.One * PlateSize);
        RenderingServer.CanvasItemAddRect(canvasItem, plate, UiStyle.Iron);
        Outline(canvasItem, plate, UiStyle.IronShadow);
        RenderingServer.CanvasItemAddCircle(canvasItem, center, 2.6f, UiStyle.Brass.Darkened(0.25f));
        RenderingServer.CanvasItemAddCircle(canvasItem, center - new Vector2(0.7f, 0.7f), 1.4f, UiStyle.Brass);
    }

    /// <summary>Two swept wings meeting at a small head: the raven, flat and dark like a forged badge.</summary>
    private static void RavenWings(Rid canvasItem, Vector2 top)
    {
        foreach (int side in new[] { -1, 1 })
        {
            var wing = new[]
            {
                top + new Vector2(side * 4f, 4f),
                top + new Vector2(side * 22f, 1f),
                top + new Vector2(side * 30f, 3f),
                top + new Vector2(side * 18f, 7f),
                top + new Vector2(side * 6f, 9f),
            };
            RenderingServer.CanvasItemAddPolygon(canvasItem, wing, new[] { UiStyle.IronLight });
        }

        RenderingServer.CanvasItemAddCircle(canvasItem, top + new Vector2(0f, 6f), 4f, UiStyle.IronLight);
        RenderingServer.CanvasItemAddCircle(canvasItem, top + new Vector2(0f, 6f), 1.4f, UiStyle.Brass);
    }

    private static void Band(Rid canvasItem, Rect2 rect, float width, Color color)
    {
        RenderingServer.CanvasItemAddRect(canvasItem, new Rect2(rect.Position, new Vector2(rect.Size.X, width)), color);
        RenderingServer.CanvasItemAddRect(canvasItem, new Rect2(rect.Position.X, rect.End.Y - width, rect.Size.X, width), color);
        RenderingServer.CanvasItemAddRect(canvasItem, new Rect2(rect.Position, new Vector2(width, rect.Size.Y)), color);
        RenderingServer.CanvasItemAddRect(canvasItem, new Rect2(rect.End.X - width, rect.Position.Y, width, rect.Size.Y), color);
    }

    private static void Outline(Rid canvasItem, Rect2 rect, Color color)
    {
        var points = new[] { rect.Position, new Vector2(rect.End.X, rect.Position.Y), rect.End, new Vector2(rect.Position.X, rect.End.Y), rect.Position };
        RenderingServer.CanvasItemAddPolyline(canvasItem, points, new[] { color });
    }

    private static void Line(Rid canvasItem, Vector2 from, Vector2 to, Color color) =>
        RenderingServer.CanvasItemAddLine(canvasItem, from, to, color);
}
