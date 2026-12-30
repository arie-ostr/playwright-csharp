using GiteaTests.Clients;
using GiteaTests.Config;
using GiteaTests.Pages;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;

namespace GiteaTests.Infrastructure;

/// <summary>
/// Base for browser tests. Each test gets an isolated browser context (from <see cref="PageTest"/>),
/// an admin API client for arranging data, and a Playwright trace that is kept only when the test fails
/// (<c>ARTIFACTS_DIR</c>; open with <c>./scripts/show-trace.sh</c>).
/// </summary>
public abstract class UiTestBase : PageTest  // [[N14]]
{
    protected static TestSettings Settings => TestSettings.Current;
    protected GiteaApiClient AdminApi { get; private set; } = null!;
    protected TestDataManager Data { get; private set; } = null!;

    /// <remarks>Locale is pinned because Gitea localises its UI from the browser language,
    /// which would change the accessible names the locators rely on.</remarks>
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = Settings.BaseUrl.ToString(),
        Locale = "en-US",
        ViewportSize = new ViewportSize { Width = 1280, Height = 800 },
    };

    // Runs after PageTest's [SetUp], so Context and Page exist.
    [SetUp]
    public async Task UiSetUp()
    {
        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Title = TestContext.CurrentContext.Test.FullName,
            Screenshots = true,
            Snapshots = true,
            Sources = true,
        });

        AdminApi = await GiteaApiClient.CreateAsync(Playwright, Settings.BaseUrl, Settings.AdminUser, Settings.AdminPassword);
        Data = new TestDataManager(AdminApi);
    }

    // Runs before PageTest closes the context, so tracing can still be stopped.
    [TearDown]
    public async Task UiTearDown()
    {
        try
        {
            await SaveTraceIfFailedAsync();
        }
        finally
        {
            await Data.DisposeAsync();
            await AdminApi.DisposeAsync();
        }
    }

    private async Task SaveTraceIfFailedAsync()  // [[N15]]
    {
        var test = TestContext.CurrentContext;
        var failed = test.Result.Outcome.Status == TestStatus.Failed;

        string? tracePath = failed
            ? Path.Combine(Settings.ArtifactsDir, $"{SafeFileName(test.Test.FullName)}.trace.zip")
            : null;
        if (tracePath is not null)
        {
            Directory.CreateDirectory(Settings.ArtifactsDir);
        }

        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });   // null path discards

        if (tracePath is not null)
        {
            TestContext.AddTestAttachment(tracePath, "Playwright trace (open at https://trace.playwright.dev)");
        }
    }

    protected async Task<DashboardPage> LoginAsAsync(TestUser user)
    {
        var loginPage = await LoginPage.OpenAsync(Page);
        return await loginPage.LoginAsync(user.Username, user.Password);
    }

    private static string SafeFileName(string name) =>
        string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) || c is '"' or '(' or ')' ? '_' : c));
}
