using GiteaTests.Clients;
using GiteaTests.Infrastructure;

namespace GiteaTests.Tests.ApiTests;

[TestFixture]
[Category("API")]
public class RepositoryApiTests : ApiTestBase
{
    [TestCase(false, TestName = "Public repository round-trips through the API")]  // [[N23]]
    [TestCase(true, TestName = "Private repository round-trips through the API")]
    public async Task Repository_round_trips(bool isPrivate)
    {
        var owner = await Data.CreateUserAsync();
        var name = TestData.UniqueName("repo");

        var created = await AdminApi.CreateRepoForUserAsync(owner.Username,
            new CreateRepoRequest(name, Description: "made by a test", Private: isPrivate));
        var fetched = await AdminApi.GetRepoAsync(owner.Username, name);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fetched.Id, Is.EqualTo(created.Id));
            Assert.That(fetched.FullName, Is.EqualTo($"{owner.Username}/{name}"));
            Assert.That(fetched.Private, Is.EqualTo(isPrivate));
            Assert.That(fetched.Owner.Login, Is.EqualTo(owner.Username));
        }
    }

    [Test]
    public async Task Private_repository_is_hidden_from_anonymous_users()
    {
        var owner = await Data.CreateUserAsync();
        var repo = await AdminApi.CreateRepoForUserAsync(owner.Username,
            new CreateRepoRequest(TestData.UniqueName("secret"), Private: true));

        await using var anonymous = await GiteaApiClient.CreateAsync(Playwright, Settings.BaseUrl);
        var response = await anonymous.Request.GetAsync($"/api/v1/repos/{repo.FullName}");

        // 404 rather than 403: Gitea does not disclose that the repository exists.
        Assert.That(response.Status, Is.EqualTo(404));
    }
}
