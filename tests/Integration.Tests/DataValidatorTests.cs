namespace Ravenscape.Integration.Tests;

public sealed class DataValidatorTests : IDisposable
{
    private readonly string _dataDirectory = Path.Combine(Path.GetTempPath(), "ravenscape-data", Guid.NewGuid().ToString("N"));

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
    public void BrokenMap_IsReported()
    {
        WriteMap("mapa_quebrado.json", """{ "id": "mapa_quebrado", "name": "X", "legend": { ".": "floor" }, "playerSpawn": { "x": 0, "z": 0 }, "rows": [ "..", "." ] }""");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("row 1"));
    }

    [Fact]
    public void FileNameDifferentFromId_IsReported()
    {
        WriteMap("outro_nome.json", """{ "id": "mapa_a", "name": "A", "legend": { ".": "floor" }, "playerSpawn": { "x": 0, "z": 0 }, "rows": [ ".." ] }""");

        var errors = DataValidator.DataValidator.Validate(_dataDirectory);

        Assert.Contains(errors, e => e.Contains("mapa_a.json"));
    }

    private void WriteMap(string fileName, string json)
    {
        string world = Path.Combine(_dataDirectory, "world");
        Directory.CreateDirectory(world);
        File.WriteAllText(Path.Combine(world, fileName), json);
    }
}
