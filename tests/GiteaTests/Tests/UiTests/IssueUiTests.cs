using GiteaTests.Clients;
using GiteaTests.Infrastructure;
using GiteaTests.Pages;

namespace GiteaTests.Tests.UiTests;

/// <summary>Arrange through the API, act in the browser, assert in both.</summary>
[TestFixture]
[Category("UI")]
public class IssueUiTests : UiTestBase
{
    [Test]
    public async Task Issue_created_via_API_can_be_closed_in_the_UI()  // [[N24]]
    {
        var user = await Data.CreateUserAsync();
        var repo = await Data.CreateRepoAsync(user);
        var issue = await AdminApi.CreateIssueAsync(user.Username, repo.Name,
            new CreateIssueRequest("Typo on the About page"));

        await LoginAsAsync(user);
        var repoPage = await RepositoryPage.OpenAsync(Page, user.Username, repo.Name);
        var issueList = await repoPage.GoToIssuesAsync();
        var issuePage = await issueList.OpenIssueAsync(issue.Title);

        await Expect(issuePage.StateLabel).ToHaveTextAsync("Open");
        await issuePage.CloseAsync();

        await Expect(issuePage.StateLabel).ToHaveTextAsync("Closed");
        await Expect(issuePage.ReopenButton).ToBeVisibleAsync();

        var saved = await AdminApi.GetIssueAsync(user.Username, repo.Name, issue.Number);
        Assert.That(saved.State, Is.EqualTo(IssueState.Closed));
    }
}
