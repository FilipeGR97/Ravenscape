using Godot;

namespace Ravenscape.Client.Data;

/// <summary>Locates the shared data/ folder (maps, items...) that both client and simulation read.</summary>
public static class DataPaths
{
    /// <summary>
    /// In development the game reads the repository's data/ folder directly (src/Client/../../data).
    /// Exported builds must ship data/ next to the executable; that is handled when exporting (Patch 10).
    /// </summary>
    public static string DataDirectory =>
        Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "..", "data"));
}
