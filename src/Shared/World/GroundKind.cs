namespace Ravenscape.Shared.World;

/// <summary>What the ground looks like on a tile. Visual only: walkability comes from <see cref="TileKind"/>.</summary>
public enum GroundKind
{
    Grass = 0,
    Path = 1,
    Stone = 2,
    Sand = 3,
    Dirt = 4,
    WildGround = 5,
    Wood = 6,
    Riverbed = 7,

    /// <summary>Moss and needles under the trees of the northern forest: darker than open grass.</summary>
    ForestFloor = 8,
}
