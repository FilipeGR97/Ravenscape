namespace Ravenscape.Shared.Protocol.Messages;

public sealed record ActionRejectedMessage(ActionRejection Reason) : ServerMessage;
