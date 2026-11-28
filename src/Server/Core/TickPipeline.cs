namespace Ravenscape.Server.Core;

/// <summary>Runs the registered systems in <see cref="TickPhase"/> order, whatever the registration order.</summary>
public sealed class TickPipeline
{
    private readonly ITickSystem[] _systems;

    public TickPipeline(IEnumerable<ITickSystem> systems)
    {
        ArgumentNullException.ThrowIfNull(systems);
        // OrderBy is stable, so systems sharing a phase keep their registration order.
        _systems = systems.OrderBy(system => system.Phase).ToArray();
    }

    public IReadOnlyList<ITickSystem> Systems => _systems;

    public void Run(TickContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        foreach (var system in _systems)
            system.Process(context);
    }
}
