namespace Ravenscape.Shared.Rules;

public static class SaveRules
{
    /// <summary>100 ticks x 600 ms = one autosave per minute.</summary>
    public const int AutosaveIntervalTicks = 100;
}
