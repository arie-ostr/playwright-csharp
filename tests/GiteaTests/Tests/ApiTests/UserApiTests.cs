using GiteaTests.Infrastructure;

namespace GiteaTests.Tests.ApiTests;

[TestFixture]
[Category("API")]
public class UserApiTests : ApiTestBase
{
    [Test]
    public async Task Admin_can_create_a_user_that_is_then_readable()  // [[N22]]
    {
        var created = await Data.CreateUserAsync();

        var fetched = await AdminApi.GetUserAsync(created.Username);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fetched.Login, Is.EqualTo(created.Username));
            Assert.That(fetched.Email, Is.EqualTo(created.Email));
            Assert.That(fetched.IsAdmin, Is.False, "test users must not be admins");
        }
    }

    [Test]
    public async Task Deleted_user_is_gone()
    {
        var user = await Data.CreateUserAsync();

        await AdminApi.DeleteUserAsync(user.Username);

        var response = await AdminApi.Request.GetAsync($"/api/v1/users/{user.Username}");
        Assert.That(response.Status, Is.EqualTo(404));
    }
}
