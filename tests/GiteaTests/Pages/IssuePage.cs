using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>Single issue, <c>/{owner}/{repo}/issues/{number}</c>.</summary>
public sealed class IssuePage(IPage page) : BasePage(page)
{
    /// <summary>"Open"/"Closed" state label; no ARIA role, so located by Gitea's semantic class.</summary>
    public ILocator StateLabel => Page.Locator(".issue-state-label");  // [[N21]]

    public ILocator CloseButton => Page.GetByRole(AriaRole.Button, new() { Name = "Close Issue" });
    public ILocator ReopenButton => Page.GetByRole(AriaRole.Button, new() { Name = "Reopen Issue" });

    public async Task CloseAsync() => await CloseButton.ClickAsync();
}
