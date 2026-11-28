namespace Ravenscape.Shared.Protocol.Messages;

/// <summary>The simulation stopped because of an unexpected error. Nothing is saved after this.</summary>
public sealed record SimulationFaultedMessage(string Error) : ServerMessage;
