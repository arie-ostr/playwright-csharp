using GiteaTests.Clients;
using GiteaTests.Config;
using Microsoft.Playwright;

namespace GiteaTests.Tests;

/// <summary>
/// Run-level hooks for the end-to-end tests (namespace <c>GiteaTests.Tests</c>; unit tests are outside it
/// and need no Gitea). Before and after the run, deletes stale test accounts (prefix <c>t-</c>,
/// older than 30 minutes) left by interrupted runs, so every run starts from a known state.
/// The age filter keeps a concurrent run against the same Gitea unaffected.
/// Full reset: <c>./scripts/reset-app.sh</c>.
/// </summary>
[SetUpFixture]  // [[N12]]
public class GlobalSetup
{
    [OneTimeSetUp]
    public static Task BeforeAllTests() => SweepStaleTestUsersAsync("before run");

    [OneTimeTearDown]
    public static Task AfterAllTests() => SweepStaleTestUsersAsync("after run");

    private static async Task SweepStaleTestUsersAsync(string when)
    {
        var settings = TestSettings.Current;
        TestContext.Progress.WriteLine($"[sweep {when}] {settings}");

        using var playwright = await Playwright.CreateAsync();
        await using var admin = await GiteaApiClient.CreateAsync(
            playwright, settings.BaseUrl, settings.AdminUser, settings.AdminPassword);

        var staleBefore = DateTimeOffset.UtcNow.AddMinutes(-30);
        var leftovers = (await admin.ListUsersAsync())
            .Where(u => u.Login.StartsWith(TestData.TestUserPrefix, StringComparison.Ordinal))
            .Where(u => u.Created < staleBefore)
            .ToList();

        foreach (var user in leftovers)
        {
            await admin.DeleteUserAsync(user.Login, purge: true);
        }
        TestContext.Progress.WriteLine($"[sweep {when}] removed {leftovers.Count} stale test user(s)");
    }
}
