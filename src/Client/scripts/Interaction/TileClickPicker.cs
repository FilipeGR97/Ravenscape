using Godot;
using Ravenscape.Client.Rendering;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Interaction;

/// <summary>
/// Turns a left click into the tile under the mouse. Walks the camera ray down through
/// the scene so clicking the side of a wall or door picks that tile, not the ground behind it.
/// Only reports the tile; deciding what the click means is up to the caller and the simulation.
/// </summary>
public partial class TileClickPicker : Node
{
    private const int RaySamples = 96;
    /// <summary>Must be at least the tallest thing on a tile (walls).</summary>
    private const float TopOfWorld = WorldRenderer.WallHeight + 0.5f;

    private Camera3D? _camera;
    private WorldRenderer? _world;

    public event Action<TilePosition, TileKind>? TileClicked;

    public void Configure(Camera3D camera, WorldRenderer world)
    {
        _camera = camera;
        _world = world;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
            return;
        if (_camera is null || _world?.Collision is null)
            return;

        if (TryPick(click.Position, out var tile))
        {
            TileClicked?.Invoke(tile, _world.Collision.GetTile(tile));
            GetViewport().SetInputAsHandled();
        }
    }

    private bool TryPick(Vector2 screenPosition, out TilePosition tile)
    {
        tile = default;
        var origin = _camera!.ProjectRayOrigin(screenPosition);
        var direction = _camera.ProjectRayNormal(screenPosition);
        if (direction.Y >= -0.0001f)
            return false; // Looking at the sky.

        float tTop = Mathf.Max(0f, (TopOfWorld - origin.Y) / direction.Y);
        float tGround = -origin.Y / direction.Y;
        for (int i = 0; i <= RaySamples; i++)
        {
            var point = origin + (direction * Mathf.Lerp(tTop, tGround, i / (float)RaySamples));
            var candidate = TileSpace.FromWorld(point);
            if (point.Y <= _world!.TileHeight(candidate))
            {
                tile = candidate;
                return _world.Collision!.Contains(tile);
            }
        }

        tile = TileSpace.FromWorld(origin + (direction * tGround));
        return _world!.Collision!.Contains(tile);
    }
}
