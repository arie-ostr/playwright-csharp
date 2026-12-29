using GiteaTests.Clients;
using GiteaTests.Infrastructure;

namespace GiteaTests.Tests.ApiTests;

[TestFixture]
[Category("API")]
public class ServerApiTests : ApiTestBase
{
    [Test]
    public async Task Version_endpoint_reports_the_pinned_Gitea_version()
    {
        await using var anonymous = await GiteaApiClient.CreateAsync(Playwright, Settings.BaseUrl);

        var version = await anonymous.GetVersionAsync();

        Assert.That(version.Version, Does.StartWith("28.5"), "docker-compose.yml pins gitea/gitea:28.5.x");
    }

    [Test]
    public async Task Wrong_password_is_rejected_with_401()
    {
        await using var intruder = await GiteaApiClient.CreateAsync(
            Playwright, Settings.BaseUrl, Settings.AdminUser, "definitely-not-the-password");

        var response = await intruder.Request.GetAsync("/api/v1/user");

        Assert.That(response.Status, Is.EqualTo(401));
    }
}
