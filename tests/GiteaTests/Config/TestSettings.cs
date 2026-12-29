namespace GiteaTests.Config;

/// <summary>
/// Test configuration, loaded once per run.
/// Secrets (the admin password) are read from environment variables only.
/// Non-secret settings resolve from: environment variable → repository <c>.env</c> → default.
/// All values pass through <see cref="SettingText.Clean"/>; GITEA_URL is validated.
/// </summary>
public sealed class TestSettings
{
    private static readonly Lazy<TestSettings> Instance = new(Load);

    public static TestSettings Current => Instance.Value;

    public required Uri BaseUrl { get; init; }
    public required string AdminUser { get; init; }
    public required string AdminPassword { get; init; }

    /// <summary>Directory for traces of failed tests.</summary>
    public required string ArtifactsDir { get; init; }

    private TestSettings() { }

    private static TestSettings Load()
    {
        var dotEnv = DotEnvFile.FindAndRead();

        (string Value, string Source)? Lookup(string name)
        {
            if (SettingText.Clean(Environment.GetEnvironmentVariable(name)) is { } fromEnv)
            {
                return (fromEnv, "the environment");
            }
            return dotEnv.TryGetValue(name, out var fromFile) ? (fromFile, ".env") : null;
        }

        string Get(string name, string fallback) => Lookup(name)?.Value ?? fallback;

        string GetSecret(string name) =>
            SettingText.Clean(Environment.GetEnvironmentVariable(name)) ?? throw new InvalidOperationException(
                $"Secret '{name}' is not set in the environment. Export it in the shell you start the tests " +
                "(or your IDE) from: on the Gitea machine 'source scripts/secrets.sh'; on another machine " +
                "copy the Gitea machine's value (./scripts/show-creds.sh there). See README, 'Credentials'.");

        var url = Lookup("GITEA_URL") ?? ("http://localhost:3000", "the default");

        return new TestSettings
        {
            BaseUrl = SettingText.ParseBaseUrl("GITEA_URL", url.Value, url.Source),
            AdminUser = Get("GITEA_ADMIN_USER", fallback: "qa-admin"),
            AdminPassword = GetSecret("GITEA_ADMIN_PASSWORD"),
            ArtifactsDir = Path.GetFullPath(Get("ARTIFACTS_DIR",
                fallback: Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts"))),
        };
    }

    /// <summary>Redacts the password so settings can be logged safely.</summary>
    public override string ToString() =>
        $"TestSettings {{ BaseUrl = {BaseUrl}, AdminUser = {AdminUser}, AdminPassword = ***, ArtifactsDir = {ArtifactsDir} }}";
}
