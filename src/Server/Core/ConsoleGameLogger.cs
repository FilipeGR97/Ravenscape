namespace Ravenscape.Server.Core;

public sealed class ConsoleGameLogger : IGameLogger
{
    public void Info(string message) => Write("INFO", message);

    public void Warning(string message) => Write("WARN", message);

    public void Error(string message, Exception? exception = null) =>
        Write("ERROR", exception is null ? message : $"{message}{Environment.NewLine}{exception}");

    private static void Write(string level, string message) =>
        Console.WriteLine($"[{DateTimeOffset.UtcNow:O}] [{level}] {message}");
}
