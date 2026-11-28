namespace Ravenscape.Integration.Tests;

/// <summary>Finds the repository root from the test binary location, so tests use the real data/ folder.</summary>
public static class RepositoryPaths
{
    public static string Root { get; } = FindRoot();

    public static string Data => Path.Combine(Root, "data");

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ravenscape.slnx")))
                return dir.FullName;
        }

        throw new DirectoryNotFoundException("Repository root (Ravenscape.slnx) not found above " + AppContext.BaseDirectory);
    }
}
