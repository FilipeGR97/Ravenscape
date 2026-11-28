using Godot;
using Ravenscape.Server.Core;

namespace Ravenscape.Client.Logging;

/// <summary>Routes simulation logs to the Godot output panel. Called from the simulation thread.</summary>
public sealed class GodotGameLogger : IGameLogger
{
    public void Info(string message) => GD.Print($"[Sim] {message}");

    public void Warning(string message) => GD.PushWarning($"[Sim] {message}");

    public void Error(string message, Exception? exception = null) =>
        GD.PushError(exception is null ? $"[Sim] {message}" : $"[Sim] {message}\n{exception}");
}
