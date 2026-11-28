namespace Ravenscape.Server.Tests.TestDoubles;

/// <summary>A unique save path under the temp folder, deleted with its directory on dispose.</summary>
public sealed class TempSaveFile : IDisposable
{
    private readonly string _directory;

    public TempSaveFile()
    {
        _directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ravenscape-tests", Guid.NewGuid().ToString("N"));
        Path = System.IO.Path.Combine(_directory, "save.db");
    }

    public string Path { get; }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }
}
