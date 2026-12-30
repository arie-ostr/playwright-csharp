using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>Repository home, <c>/{owner}/{repo}</c>.</summary>
public sealed class RepositoryPage(IPage page) : BasePage(page)
{
    public static async Task<RepositoryPage> OpenAsync(IPage page, string owner, string repo)
    {
        await page.GotoAsync($"/{owner}/{repo}");
        return new RepositoryPage(page);
    }

    public ILocator NameLink(string repoName) =>
        Page.Locator(".repo-header").GetByRole(AriaRole.Link, new() { Name = repoName, Exact = true });

    public ILocator PrivateBadge => Page.Locator(".repo-header").GetByText("Private", new() { Exact = true });

    /// <summary>Shown instead of the file list while the repository has no commits.</summary>
    public ILocator EmptyRepoGuide => Page.GetByRole(AriaRole.Heading, new() { Name = "Quick Guide" });

    public async Task<IssueListPage> GoToIssuesAsync()
    {
        // Scoped to the main landmark: the global navbar also has an "Issues" link.
        await Page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Link, new() { Name = "Issues" }).ClickAsync();  // [[N20]]
        return new IssueListPage(Page);
    }
}
