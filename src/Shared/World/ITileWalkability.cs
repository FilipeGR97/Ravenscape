namespace Ravenscape.Shared.World;

/// <summary>Answers "can something stand on this tile right now?" for the pathfinder.</summary>
public interface ITileWalkability
{
    bool IsWalkable(TilePosition tile);
}
