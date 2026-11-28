namespace Ravenscape.Shared.Rules;

public static class InputRules
{
    /// <summary>
    /// Commands beyond this per tick are dropped. Cheap flood protection that will
    /// matter once a network connection exists; enforced the same way offline.
    /// </summary>
    public const int MaxCommandsPerTick = 50;
}
