using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>Home page after sign-in, <c>/</c>.</summary>
public sealed class DashboardPage(IPage page) : BasePage(page)
{
    /// <summary>The main landmark, labelled "&lt;username&gt; - Dashboard" by Gitea.</summary>
    public ILocator MainArea(string username) =>
        Page.GetByRole(AriaRole.Main, new() { Name = $"{username} - Dashboard" });

    public async Task<NewRepositoryPage> StartNewRepositoryAsync() => await NewRepositoryPage.OpenAsync(Page);
}
