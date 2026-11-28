namespace Ravenscape.Shared.Gathering;

/// <summary>How a log burns in a campfire (Survival), from data/skills/fires.json.</summary>
public sealed record FireDefinition(
    string LogItemId,
    int Level,
    int Xp,
    int BurnTicks,
    int AttemptTicks,
    SuccessChance Success);
