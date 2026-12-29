using GiteaTests.Infrastructure;

namespace GiteaTests.Tests.UiTests;

[TestFixture]
[Category("UI")]
public class RepositoryUiTests : UiTestBase
{
    [Test]
    public async Task User_creates_a_private_repository_through_the_form()
    {
        var user = await Data.CreateUserAsync();
        var repoName = TestData.UniqueName("ui-repo");
        var dashboard = await LoginAsAsync(user);

        var newRepoPage = await dashboard.StartNewRepositoryAsync();
        var repoPage = await newRepoPage.CreateAsync(repoName, "Created through the UI", isPrivate: true);

        await Expect(repoPage.NameLink(repoName)).ToBeVisibleAsync();
        await Expect(repoPage.PrivateBadge).ToBeVisibleAsync();
        await Expect(repoPage.EmptyRepoGuide).ToBeVisibleAsync();

        var saved = await AdminApi.GetRepoAsync(user.Username, repoName);
        Assert.That(saved.Private, Is.True);
    }
}
