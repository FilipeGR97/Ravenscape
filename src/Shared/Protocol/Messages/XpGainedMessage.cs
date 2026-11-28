namespace Ravenscape.Shared.Protocol.Messages;

/// <summary>Feedback for a single XP gain ("+20 Lenharia"). <see cref="NewLevel"/> is set only when a level was reached.</summary>
public sealed record XpGainedMessage(string SkillId, int Amount, int? NewLevel) : ServerMessage;
