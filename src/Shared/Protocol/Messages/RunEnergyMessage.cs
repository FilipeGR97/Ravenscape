namespace Ravenscape.Shared.Protocol.Messages;

/// <summary>Run orb state. Sent at start and whenever the shown percent or the on/off state changes.</summary>
/// <param name="Percent">Whole percent of the bar, 0 to 100.</param>
public sealed record RunEnergyMessage(int Percent, bool Running) : ServerMessage;
