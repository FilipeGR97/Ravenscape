using System.Collections.Concurrent;
using Ravenscape.Server.Core;

namespace Ravenscape.Server.Tests.TestDoubles;

/// <summary>Thread-safe logger that keeps every entry for assertions.</summary>
public sealed class RecordingLogger : IGameLogger
{
    private readonly ConcurrentQueue<(string Level, string Message)> _entries = new();

    public IReadOnlyList<(string Level, string Message)> Entries => _entries.ToArray();

    public IEnumerable<string> Errors => Entries.Where(e => e.Level == "ERROR").Select(e => e.Message);

    public IEnumerable<string> Warnings => Entries.Where(e => e.Level == "WARN").Select(e => e.Message);

    public void Info(string message) => _entries.Enqueue(("INFO", message));

    public void Warning(string message) => _entries.Enqueue(("WARN", message));

    public void Error(string message, Exception? exception = null) => _entries.Enqueue(("ERROR", message));
}
