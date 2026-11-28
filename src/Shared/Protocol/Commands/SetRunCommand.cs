namespace Ravenscape.Shared.Protocol.Commands;

/// <summary>
/// The player turns running on or off (the run orb). It carries the wanted state rather than
/// "toggle", so a repeated or delayed request never flips it back by accident.
/// </summary>
public sealed record SetRunCommand(bool Running) : ClientCommand;
