namespace GiteaTests.Config;

/// <summary>
/// Normalises setting values from the environment or <c>.env</c>, which are often pasted between
/// shells and machines: surrounding whitespace, CR from Windows line endings, zero-width characters
/// and one pair of matching surrounding quotes are removed. Empty results count as unset.
/// </summary>
internal static class SettingText  // [[N05]]
{
    private static readonly char[] Invisible = ['\u200B', '\u200C', '\u200D', '\u2060', '\uFEFF'];

    public static string? Clean(string? raw)
    {
        if (raw is null)
        {
            return null;
        }

        var value = raw.Trim().Trim(Invisible).Trim();
        if (value.Length >= 2 && value[0] is '"' or '\'' && value[^1] == value[0])
        {
            value = value[1..^1].Trim();
        }
        return value.Length > 0 ? value : null;
    }

    /// <summary>
    /// Parses a base URL: absolute, http or https, with a host. Query and fragment are dropped and the
    /// path is normalised to end in exactly one slash.
    /// </summary>
    public static Uri ParseBaseUrl(string name, string value, string source)
    {
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && uri.Host.Length > 0)
        {
            return new Uri(uri.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/");
        }
        throw new InvalidOperationException(
            $"{name} from {source} is '{value}', which is not an absolute http(s) URL. Example: http://localhost:3000");
    }
}
