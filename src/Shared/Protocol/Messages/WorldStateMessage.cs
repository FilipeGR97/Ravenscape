namespace Ravenscape.Shared.Protocol.Messages;

public sealed record WorldStateMessage(long WorldTick) : ServerMessage;
