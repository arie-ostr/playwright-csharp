using System.Text.RegularExpressions;
using GiteaTests.Infrastructure;
using GiteaTests.Pages;

namespace GiteaTests.Tests.UiTests;

[TestFixture]
[Category("UI")]
public class LoginTests : UiTestBase
{
    [Test]
    public async Task Valid_credentials_open_the_users_dashboard()
    {
        var user = await Data.CreateUserAsync();

        var dashboard = await LoginAsAsync(user);

        await Expect(dashboard.MainArea(user.Username)).ToBeVisibleAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex($"{user.Username} - Dashboard"));
        Assert.That(await dashboard.NavBar.GetSignedInUsernameAsync(), Is.EqualTo(user.Username));
    }

    [Test]
    public async Task Wrong_password_shows_an_error_and_stays_on_login()  // [[N25]]
    {
        var user = await Data.CreateUserAsync();
        var loginPage = await LoginPage.OpenAsync(Page);

        await loginPage.LoginExpectingErrorAsync(user.Username, "wrong-password");

        await Expect(loginPage.ErrorMessage).ToHaveTextAsync("Username or password is incorrect.");
        await Expect(Page).ToHaveURLAsync(new Regex("/user/login"));
    }

    [Test]
    public async Task User_can_sign_out()
    {
        var user = await Data.CreateUserAsync();
        var dashboard = await LoginAsAsync(user);

        await dashboard.NavBar.SignOutAsync();

        await Expect(dashboard.NavBar.SignInLink).ToBeVisibleAsync();
    }
}
