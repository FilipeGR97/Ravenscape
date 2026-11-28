namespace Ravenscape.Shared.World;

/// <summary>Where a building stands, so the client can draw its roof. Its walls and doors are in the map rows.</summary>
public sealed record BuildingFootprint(int X, int Z, int Width, int Height, string Style);
