using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.World;

/// <summary>Reads and validates data/world/run_energy.json.</summary>
public static class RunEnergyLoader
{
    public static string FilePath(string dataDirectory) => Path.Combine(dataDirectory, "world", "run_energy.json");

    public static RunEnergySettings Load(string dataDirectory)
    {
        string path = FilePath(dataDirectory);
        return Parse(DataJson.ReadFile(path), path);
    }

    public static RunEnergySettings Parse(string json, string sourceName)
    {
        var file = DataJson.Deserialize<RunEnergyFile>(json, sourceName);
        int max = Positive(file.MaxEnergy, sourceName, "maxEnergy");
        var settings = new RunEnergySettings(
            max,
            Positive(file.DrainPerTile, sourceName, "drainPerTile"),
            Positive(file.RegenPerTickResting, sourceName, "regenPerTickResting"),
            Positive(file.RegenPerTickMoving, sourceName, "regenPerTickMoving"),
            Positive(file.MinEnergyToStart, sourceName, "minEnergyToStart"));

        if (settings.MinEnergyToStart > max)
            throw new GameDataException($"{sourceName}: 'minEnergyToStart' cannot be above 'maxEnergy'.");
        if (settings.DrainPerTile > max || settings.RegenPerTickResting > max || settings.RegenPerTickMoving > max)
            throw new GameDataException($"{sourceName}: drain and regeneration per tick cannot be above 'maxEnergy'.");
        return settings;
    }

    private static int Positive(int? value, string source, string field)
    {
        if (value is not int number || number <= 0)
            throw new GameDataException($"{source}: '{field}' must be a whole number greater than 0.");
        return number;
    }

    private sealed class RunEnergyFile
    {
        public int? MaxEnergy { get; set; }

        public int? DrainPerTile { get; set; }

        public int? RegenPerTickResting { get; set; }

        public int? RegenPerTickMoving { get; set; }

        public int? MinEnergyToStart { get; set; }
    }
}
