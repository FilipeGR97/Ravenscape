namespace Ravenscape.Shared.World;

public enum TileKind
{
    Floor = 0,
    Wall = 1,

    /// <summary>Blocks movement while closed. Open/closed state lives in the simulation, not the map.</summary>
    Door = 2,

    /// <summary>Rivers and lakes: never walkable.</summary>
    Water = 3,
}
