using GiteaTests.Pages.Components;
using Microsoft.Playwright;

namespace GiteaTests.Pages;

/// <summary>
/// Base page object. Conventions: page objects expose locators and actions but never assert;
/// navigating actions return the destination page object; locators are properties, resolved on each use.
/// </summary>
public abstract class BasePage(IPage page)  // [[N16]]
{
    protected IPage Page { get; } = page;

    public NavBar NavBar => new(Page);
}
