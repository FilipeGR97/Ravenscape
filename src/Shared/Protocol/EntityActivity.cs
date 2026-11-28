namespace Ravenscape.Shared.Protocol;

/// <summary>What an entity is doing this tick, so the client can play the right animation and sound.</summary>
public enum EntityActivity
{
    Idle = 0,
    Woodcutting = 1,
    Mining = 2,
    Firemaking = 3,
}
