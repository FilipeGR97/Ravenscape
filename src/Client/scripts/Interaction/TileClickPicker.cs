using Godot;
using Ravenscape.Client.Rendering;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Interaction;

/// <summary>
/// Finds the tile under the mouse. Walks the camera ray down through the scene so clicking the
/// side of a wall, the crown of a tree or a door picks that tile, not the ground behind it.
/// Only reports tiles; what a click means is decided by the caller, and its outcome by the simulation.
/// </summary>
public partial class TileClickPicker : Node
{
    private const int RaySamples = 160;

    /// <summary>Must be at least the tallest thing on a tile (roof ridges, trees).</summary>
    private const float TopOfWorld = 11f;

    private Camera3D? _camera;
    private CollisionMap? _collision;
    private Func<TilePosition, float> _heightAt = _ => 0f;
    private TilePosition? _hovered;

    /// <summary>Left click on a tile. The flag is true when Shift is held (examine).</summary>
    public event Action<TilePosition, bool>? TileClicked;

    /// <summary>The tile under the mouse (null when off the map), reported on every mouse move.</summary>
    public event Action<TilePosition?>? HoverChanged;

    /// <summary>Last tile under the mouse, so callers can refresh its text when the world changes.</summary>
    public TilePosition? Hovered => _hovered;

    public void Configure(Camera3D camera, CollisionMap collision, Func<TilePosition, float> heightAt)
    {
        _camera = camera;
        _collision = collision;
        _heightAt = heightAt;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click when TryPick(click.Position, out var tile):
                TileClicked?.Invoke(tile, click.ShiftPressed);
                GetViewport().SetInputAsHandled();
                break;
            case InputEventMouseMotion motion:
                // Reported on every move (not only on change) so the action text comes back after the panel hid it.
                _hovered = TryPick(motion.Position, out var hovered) ? hovered : null;
                HoverChanged?.Invoke(_hovered);
                break;
        }
    }

    private bool TryPick(Vector2 screenPosition, out TilePosition tile)
    {
        tile = default;
        if (_camera is null || _collision is null)
            return false;

        var origin = _camera.ProjectRayOrigin(screenPosition);
        var direction = _camera.ProjectRayNormal(screenPosition);
        if (direction.Y >= -0.0001f)
            return false; // Looking at the sky.

        float tTop = Mathf.Max(0f, (TopOfWorld - origin.Y) / direction.Y);
        float tGround = -origin.Y / direction.Y;
        for (int i = 0; i <= RaySamples; i++)
        {
            var point = origin + (direction * Mathf.Lerp(tTop, tGround, i / (float)RaySamples));
            var candidate = TileSpace.FromWorld(point);
            if (point.Y <= _heightAt(candidate))
            {
                tile = candidate;
                return _collision.Contains(tile);
            }
        }

        tile = TileSpace.FromWorld(origin + (direction * tGround));
        return _collision.Contains(tile);
    }
}
