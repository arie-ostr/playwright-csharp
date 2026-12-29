namespace GiteaTests.Config;

/// <summary>
/// Minimal KEY=VALUE reader for the repository's <c>.env</c> (non-secret settings only).
/// Searches upward from the test binary directory. Follows Docker Compose's rules where they matter:
/// <c>#</c> starts a comment line, and in an unquoted value <c> #</c> starts an inline comment.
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

    internal static Dictionary<string, string> Parse(IEnumerable<string> lines)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var raw in lines)
        {
            var line = SettingText.Clean(raw);
            if (line is null || line.StartsWith('#') || !line.Contains('='))
            {
                continue;
            }

            var parts = line.Split('=', 2);
            var value = parts[1].Trim();
            if (value.Length > 0 && value[0] is not ('"' or '\''))
            {
                var comment = value.IndexOf(" #", StringComparison.Ordinal);
                if (comment >= 0)
                {
                    value = value[..comment];
                }
            }

            var key = parts[0].Trim();
            if (SettingText.Clean(value) is { } cleaned && key.Length > 0)
            {
                result[key] = cleaned;
            }
        }
        return result;
    }
}
