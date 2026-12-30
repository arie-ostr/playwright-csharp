using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>Sign-in page, <c>/user/login</c>.</summary>
public sealed class LoginPage : BasePage
{
    private LoginPage(IPage page) : base(page) { }

    public static async Task<LoginPage> OpenAsync(IPage page)
    {
        await page.GotoAsync("/user/login");
        return new LoginPage(page);
    }

    public ILocator UsernameInput => Page.GetByLabel("Username or Email Address");
    public ILocator PasswordInput => Page.GetByLabel("Password", new() { Exact = true });
    public ILocator SignInButton => Page.GetByRole(AriaRole.Button, new() { Name = "Sign In" });

    /// <summary>Error banner; no ARIA role, so located by Gitea's semantic class.</summary>
    public ILocator ErrorMessage => Page.Locator(".flash-error");

    public async Task<DashboardPage> LoginAsync(string username, string password)
    {
        await SubmitCredentialsAsync(username, password);
        // Wait for the login redirect to complete so an immediate navigation cannot abort it.
        await Page.WaitForURLAsync(url => !url.Contains("/user/login"));  // [[N18]]
        return new DashboardPage(Page);
    }

    /// <summary>Submits credentials expecting rejection; stays on this page.</summary>
    public async Task<LoginPage> LoginExpectingErrorAsync(string username, string password)
    {
        await SubmitCredentialsAsync(username, password);
        return this;
    }

    private async Task SubmitCredentialsAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await SignInButton.ClickAsync();
    }
}
