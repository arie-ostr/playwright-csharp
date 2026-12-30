using GiteaTests.Clients;

namespace GiteaTests.Support;

/// <summary>
/// Creates per-test data through the API and deletes it on dispose, regardless of test outcome.
/// Purging a user removes their repositories and issues as well.
/// </summary>
public sealed class TestDataManager(GiteaApiClient adminApi) : IAsyncDisposable  // [[N11]]
{
    private readonly List<string> _createdUsers = [];

    public async Task<TestUser> CreateUserAsync(string prefix = "user")
    {
        var username = TestData.TestUserPrefix + TestData.UniqueName(prefix);
        var user = new TestUser(username, TestData.RandomPassword(), $"{username}@example.test");

        await adminApi.CreateUserAsync(new CreateUserRequest(user.Username, user.Email, user.Password));
        _createdUsers.Add(user.Username);
        return user;
    }

    public Task<Repository> CreateRepoAsync(TestUser owner, string description = "Created by a test", bool autoInit = true) =>
        adminApi.CreateRepoForUserAsync(owner.Username,
            new CreateRepoRequest(TestData.UniqueName("repo"), description, AutoInit: autoInit));

    public async ValueTask DisposeAsync()
    {
        foreach (var username in _createdUsers)
        {
            try
            {
                await adminApi.DeleteUserAsync(username, purge: true);
            }
            catch (Exception e)
            {
                // Cleanup failures must not mask the test result.
                TestContext.Progress.WriteLine($"[cleanup] could not delete {username}: {e.Message}");
            }
        }
        _createdUsers.Clear();
    }
}
