namespace Ravenscape.Server.Core;

/// <summary>
/// Fixed processing order inside every tick. The numeric values define the order;
/// never reorder without updating the documentation and the tests.
/// </summary>
public enum TickPhase
{
    Inputs = 0,
    Movement = 1,
    Npcs = 2,
    Combat = 3,
    Skills = 4,
    Saves = 5,
    StateOutput = 6,
}
