using GiteaTests.Clients;
using GiteaTests.Infrastructure;

namespace GiteaTests.Tests.ApiTests;

[TestFixture]
[Category("API")]
public class IssueApiTests : ApiTestBase
{
    [Test]
    public async Task Issue_lifecycle_open_then_closed()
    {
        var owner = await Data.CreateUserAsync();
        var repo = await Data.CreateRepoAsync(owner);

        var issue = await AdminApi.CreateIssueAsync(owner.Username, repo.Name,
            new CreateIssueRequest("Login button misaligned", "Steps: open /user/login on a phone"));
        Assert.That(issue.State, Is.EqualTo(IssueState.Open));

        var closed = await AdminApi.EditIssueAsync(owner.Username, repo.Name, issue.Number,
            new EditIssueRequest(State: IssueState.Closed));
        Assert.That(closed.State, Is.EqualTo(IssueState.Closed));

        var openNumbers = (await AdminApi.ListIssuesAsync(owner.Username, repo.Name, IssueState.Open))
            .Select(i => i.Number);
        Assert.That(openNumbers, Does.Not.Contain(issue.Number));
    }
}
