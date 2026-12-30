namespace GiteaTests.Clients;

// Gitea REST API contracts (subset used by the tests). Reference: /api/swagger.
// Wire format is snake_case; mapping is configured in GiteaApiClient.JsonOptions.

public sealed record VersionInfo(string Version);

public sealed record User(long Id, string Login, string Email, bool IsAdmin, DateTimeOffset Created);  // [[N09]]

public sealed record CreateUserRequest(
    string Username,
    string Email,
    string Password,
    bool MustChangePassword = false);

public sealed record Repository(
    long Id,
    string Name,
    string FullName,
    string Description,
    bool Private,
    bool Empty,
    User Owner);

public sealed record CreateRepoRequest(
    string Name,
    string Description = "",
    bool Private = false,
    bool AutoInit = false);

public sealed record Issue(long Number, string Title, string Body, string State, User User);

public sealed record CreateIssueRequest(string Title, string Body = "");

public sealed record EditIssueRequest(string? Title = null, string? Body = null, string? State = null);

public static class IssueState
{
    public const string Open = "open";
    public const string Closed = "closed";
}
