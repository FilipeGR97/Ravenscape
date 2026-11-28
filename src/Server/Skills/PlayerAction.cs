namespace Ravenscape.Server.Skills;

/// <summary>A long-running thing the player is doing (gathering, lighting fires). Any new click replaces it.</summary>
public abstract class PlayerAction
{
    /// <summary>Tick of the next attempt; set when the player arrives and starts working.</summary>
    public long? NextAttemptTick { get; set; }
}
