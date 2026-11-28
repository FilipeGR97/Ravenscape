namespace Ravenscape.Server.Core;

/// <summary>Logging seam so the simulation never depends on the engine or a specific logging library.</summary>
public interface IGameLogger
{
    void Info(string message);

    void Warning(string message);

    void Error(string message, Exception? exception = null);
}
