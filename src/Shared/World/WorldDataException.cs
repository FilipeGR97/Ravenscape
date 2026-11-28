namespace Ravenscape.Shared.World;

/// <summary>A map file is missing, malformed or inconsistent. The message names the file and the problem.</summary>
public sealed class WorldDataException : Exception
{
    public WorldDataException(string message)
        : base(message)
    {
    }

    public WorldDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
