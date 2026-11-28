namespace Ravenscape.Server.Skills;

/// <summary>Lighting campfires, one after another, while logs of this kind remain.</summary>
public sealed class FiremakingAction : PlayerAction
{
    public FiremakingAction(string logItemId) => LogItemId = logItemId ?? throw new ArgumentNullException(nameof(logItemId));

    public string LogItemId { get; }
}
