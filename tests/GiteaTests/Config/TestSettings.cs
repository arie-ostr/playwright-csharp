namespace GiteaTests.Config;

/// <summary>
/// Test configuration, loaded once per run.
/// Secrets (the admin password) are read from environment variables only.
/// Non-secret settings resolve from: environment variable → repository <c>.env</c> → default.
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

        string? FromEnv(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } v ? v : null;

        string Get(string name, string fallback) =>
            FromEnv(name) ?? (dotEnv.TryGetValue(name, out var fromFile) && fromFile.Length > 0 ? fromFile : fallback);

        string GetSecret(string name) =>
            FromEnv(name) ?? throw new InvalidOperationException(
                $"Secret '{name}' is not set in the environment. Export it in the shell you start the tests " +
                "(or your IDE) from: on the Gitea machine 'source scripts/secrets.sh'; on another machine " +
                "copy the Gitea machine's value (./scripts/show-creds.sh there). See README, 'Credentials'.");

        return new TestSettings
        {
            BaseUrl = new Uri(Get("GITEA_URL", fallback: "http://localhost:3000")),
            AdminUser = Get("GITEA_ADMIN_USER", fallback: "qa-admin"),
            AdminPassword = GetSecret("GITEA_ADMIN_PASSWORD"),
            ArtifactsDir = Get("ARTIFACTS_DIR",
                fallback: Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts")),
        };
    }

    /// <summary>Redacts the password so settings can be logged safely.</summary>
    public override string ToString() =>
        $"TestSettings {{ BaseUrl = {BaseUrl}, AdminUser = {AdminUser}, AdminPassword = ***, ArtifactsDir = {ArtifactsDir} }}";
}
