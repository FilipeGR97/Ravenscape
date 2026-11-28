namespace Ravenscape.Server.Persistence;

/// <summary>Any failure reading or writing the save. Callers must surface it, never ignore it.</summary>
public sealed class PersistenceException : Exception
{
    public PersistenceException(string message)
        : base(message)
    {
    }

    public PersistenceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
