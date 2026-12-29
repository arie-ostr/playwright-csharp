using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>Repository issue list, <c>/{owner}/{repo}/issues</c>.</summary>
public sealed class IssueListPage(IPage page) : BasePage(page)
{
    public static async Task<IssueListPage> OpenAsync(IPage page, string owner, string repo)
    {
        await page.GotoAsync($"/{owner}/{repo}/issues");
        return new IssueListPage(page);
    }

    private ILocator List => Page.Locator("#issue-list");

    public ILocator IssueLink(string title) => List.GetByRole(AriaRole.Link, new() { Name = title, Exact = true });

    public async Task<IssuePage> OpenIssueAsync(string title)
    {
        await IssueLink(title).ClickAsync();
        return new IssuePage(Page);
    }
}
