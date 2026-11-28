namespace Ravenscape.Shared.Protocol.Messages;

public sealed record SaveResultMessage(bool Success, long WorldTick, string? Error) : ServerMessage;
