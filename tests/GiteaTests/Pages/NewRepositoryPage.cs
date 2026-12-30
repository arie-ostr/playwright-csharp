using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>New repository form, <c>/repo/create</c>.</summary>
public sealed class NewRepositoryPage : BasePage
{
    private NewRepositoryPage(IPage page) : base(page) { }

    public static async Task<NewRepositoryPage> OpenAsync(IPage page)
    {
        await page.GotoAsync("/repo/create");
        return new NewRepositoryPage(page);
    }

    public ILocator NameInput => Page.GetByLabel("Repository Name");
    public ILocator DescriptionInput => Page.GetByLabel("Description");
    public ILocator CreateButton => Page.GetByRole(AriaRole.Button, new() { Name = "Create Repository" });

    // Fomantic-UI checkbox: the label is a sibling without for="", so GetByLabel cannot resolve it.
    // Scope to the widget by its text, then select the checkbox by role.
    private ILocator PrivateCheckbox => Page.Locator(".ui.checkbox")  // [[N19]]
        .Filter(new() { HasText = "Make repository private" })
        .GetByRole(AriaRole.Checkbox);

    public async Task<RepositoryPage> CreateAsync(string name, string description = "", bool isPrivate = false)
    {
        await NameInput.FillAsync(name);
        await DescriptionInput.FillAsync(description);
        await PrivateCheckbox.SetCheckedAsync(isPrivate);
        await CreateButton.ClickAsync();
        return new RepositoryPage(Page);
    }
}
