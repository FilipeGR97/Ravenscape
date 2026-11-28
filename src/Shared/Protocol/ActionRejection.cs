namespace Ravenscape.Shared.Protocol;

/// <summary>Why the simulation refused a player request. The client turns it into a message.</summary>
public enum ActionRejection
{
    TooFar = 0,
    Unreachable = 1,
    NotADoor = 2,

    /// <summary>Someone is standing in the doorway, so the door cannot close.</summary>
    DoorwayOccupied = 3,

    /// <summary>The clicked tile has no tree, rock or other resource.</summary>
    NothingToGather = 4,

    /// <summary>The inventory slot does not hold an item that can be used that way.</summary>
    InvalidItem = 5,

    /// <summary>Run energy is too low to start running.</summary>
    NotEnoughRunEnergy = 6,
}
