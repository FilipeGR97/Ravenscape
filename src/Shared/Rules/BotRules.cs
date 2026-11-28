namespace Ravenscape.Shared.Rules;

public static class BotRules
{
    /// <summary>Random tiles a bot tries per decision before it just waits again.</summary>
    public const int MaxWanderAttempts = 10;

    /// <summary>Upper bound for idle time in map data (about 10 minutes); keeps random ranges safe.</summary>
    public const int MaxIdleTicks = 1000;
}
