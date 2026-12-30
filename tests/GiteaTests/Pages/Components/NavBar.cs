using Microsoft.Playwright;

namespace GiteaTests.Pages.Components;

/// <summary>Top navigation bar, present on every page.</summary>
public sealed class NavBar(IPage page)
{
    // The user menu trigger is an avatar with no text or role. data-signed-in-username is a stable,
    // app-owned attribute that exists only for an authenticated session.
    private ILocator UserMenu => page.Locator("[data-signed-in-username]");  // [[N17]]

    /// <summary>The signed-in username, or null when signed out.</summary>
    public async Task<string?> GetSignedInUsernameAsync() =>
        await UserMenu.CountAsync() == 0 ? null : await UserMenu.GetAttributeAsync("data-signed-in-username");

    public ILocator SignInLink => page.GetByRole(AriaRole.Link, new() { Name = "Sign In" });

    public async Task SignOutAsync()
    {
        await UserMenu.ClickAsync();
        // Gitea's dropdown script assigns role="menuitem" to items at runtime, overriding the <a> link role.
        await UserMenu.GetByRole(AriaRole.Menuitem, new() { Name = "Sign Out" }).ClickAsync();
    }
}
