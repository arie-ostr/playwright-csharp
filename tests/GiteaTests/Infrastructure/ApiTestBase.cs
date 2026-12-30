using GiteaTests.Clients;
using GiteaTests.Config;
using Microsoft.Playwright.NUnit;

namespace GiteaTests.Infrastructure;

/// <summary>Base for API tests: no browser; provides an admin client and per-test data management.</summary>
public abstract class ApiTestBase : PlaywrightTest  // [[N13]]
{
    protected static TestSettings Settings => TestSettings.Current;

    protected GiteaApiClient AdminApi { get; private set; } = null!;

    protected TestDataManager Data { get; private set; } = null!;

    [SetUp]
    public async Task CreateApiClients()
    {
        AdminApi = await GiteaApiClient.CreateAsync(Playwright, Settings.BaseUrl, Settings.AdminUser, Settings.AdminPassword);
        Data = new TestDataManager(AdminApi);
    }

    [TearDown]
    public async Task DisposeApiClients()
    {
        await Data.DisposeAsync();
        await AdminApi.DisposeAsync();
    }
}
