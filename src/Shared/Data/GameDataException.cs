namespace Ravenscape.Shared.Data;

/// <summary>A data file (map, combat rules, items...) is missing, malformed or inconsistent. The message names the file and the problem.</summary>
public sealed class GameDataException : Exception
{
    public GameDataException(string message)
        : base(message)
    {
    }

    public GameDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
