namespace Ravenscape.Server.Persistence;

/// <summary>Run energy (hundredths of a percent) and whether running was on.</summary>
public sealed record SavedRunState(int Energy, bool Running);
