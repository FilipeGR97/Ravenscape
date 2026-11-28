using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>Converts between simulation tiles and Godot world space. One tile is one metre.</summary>
public static class TileSpace
{
    public static Vector3 Center(TilePosition tile) => new(tile.X + 0.5f, 0f, tile.Z + 0.5f);

    public static TilePosition FromWorld(Vector3 point) =>
        new(Mathf.FloorToInt(point.X), Mathf.FloorToInt(point.Z));
}
