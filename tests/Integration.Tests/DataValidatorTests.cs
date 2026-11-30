namespace Ravenscape.Integration.Tests;

/// <summary>Runs the validator on a private copy of the real data folder, breaking one thing at a time.</summary>
public sealed class DataValidatorTests : IDisposable
{
    private readonly string _dataDirectory = Path.Combine(Path.GetTempPath(), "ravenscape-data", Guid.NewGuid().ToString("N"));

    public DataValidatorTests() => CopyDirectory(RepositoryPaths.Data, _dataDirectory);

    public void Dispose()
    {
        if (Directory.Exists(_dataDirectory))
            Directory.Delete(_dataDirectory, recursive: true);
    }

    [Fact]
    public void RealDataFolder_HasNoErrors()
    {
        var errors = DataValidator.DataValidator.Validate(RepositoryPaths.Data);

        Assert.Empty(errors);
    }

    [Fact]
    public void BrokenWorldMap_IsReported()
    {
        Replace("world/mundo.json", "\"rows\": [", "\"rows\": [ \"...\",");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("row 1"));
    }

    [Fact]
    public void ObjectOfUnknownType_IsReported()
    {
        Replace("world/mundo.json", "\"type\": \"rock_iron\"", "\"type\": \"rock_mithril\"");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("unknown type 'rock_mithril'"));
    }

    [Fact]
    public void DecorationOfUnknownType_IsReported()
    {
        Replace("world/mundo.json", "\"type\": \"lamp_post\"", "\"type\": \"lamp_neon\"");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("unknown type 'lamp_neon'"));
    }

    [Fact]
    public void BuildingOfUnknownStyle_IsReported()
    {
        Replace("world/mundo.json", "\"style\": \"stone_house\"", "\"style\": \"glass_tower\"");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("unknown style 'glass_tower'"));
    }

    [Fact]
    public void RegionWithUnknownAtmosphere_IsReported()
    {
        Replace("world/mundo.json", "\"atmosphere\": \"city\"", "\"atmosphere\": \"neon\"");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("unknown atmosphere 'neon'"));
    }

    [Fact]
    public void BrokenRunEnergy_IsReportedEvenWithOtherErrors()
    {
        // Another file broken on its own stops the full content check; run_energy must still be read.
        File.WriteAllText(Path.Combine(_dataDirectory, "world", "atmosphere.json"), "{ not json");
        File.WriteAllText(Path.Combine(_dataDirectory, "world", "run_energy.json"), "{ not json");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("run_energy"));
    }

    [Fact]
    public void ResourceWithUnknownProduct_IsReported()
    {
        Replace("world/resource_nodes.json", "\"product\": \"ore_tin\"", "\"product\": \"ore_tinn\"");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("unknown product 'ore_tinn'"));
    }

    [Fact]
    public void MissingMessage_IsReported()
    {
        Replace("skills/messages.json", "\"inventory_full\":", "\"inventory_full_old\":");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("missing message 'inventory_full'"));
    }

    private void Replace(string relativePath, string find, string replace)
    {
        string path = Path.Combine(_dataDirectory, relativePath);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text);
        File.WriteAllText(path, text.Replace(find, replace));
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (string dir in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(target, Path.GetRelativePath(source, dir)));
        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
            File.Copy(file, Path.Combine(target, Path.GetRelativePath(source, file)));
    }
}
