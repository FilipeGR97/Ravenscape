namespace Ravenscape.Server.Core;

/// <summary>A game system that runs once per tick during its phase.</summary>
public interface ITickSystem
{
    TickPhase Phase { get; }

    void Process(TickContext context);
}
