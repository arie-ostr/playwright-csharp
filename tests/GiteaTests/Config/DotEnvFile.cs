namespace GiteaTests.Config;

/// <summary>
/// Minimal KEY=VALUE reader for the repository's <c>.env</c> (non-secret settings only).
/// Searches upward from the test binary directory.
/// </summary>
internal static class DotEnvFile
{
    public static IReadOnlyDictionary<string, string> FindAndRead()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, ".env");
            if (File.Exists(candidate))
            {
                return Parse(File.ReadAllLines(candidate));
            }
        }
        return new Dictionary<string, string>();
    }

    private static Dictionary<string, string> Parse(IEnumerable<string> lines) =>
        lines.Select(line => line.Trim())
             .Where(line => line.Length > 0 && !line.StartsWith('#') && line.Contains('='))
             .Select(line => line.Split('=', 2))
             .ToDictionary(kv => kv[0].Trim(), kv => kv[1].Trim().Trim('"'));
}
