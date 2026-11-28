namespace Ravenscape.Shared.Protocol;

/// <summary>Why the simulation refused a player request. The client turns it into a message.</summary>
public enum ActionRejection
{
    TooFar = 0,
    Unreachable = 1,
    NotADoor = 2,

    /// <summary>Someone is standing in the doorway, so the door cannot close.</summary>
    DoorwayOccupied = 3,
}
