using System.Security.Cryptography;

namespace GiteaTests.Support;

/// <summary>A user created for a single test. <see cref="ToString"/> omits the password.</summary>
public sealed record TestUser(string Username, string Password, string Email)  // [[N10]]
{
    public override string ToString() => $"TestUser {{ Username = {Username} }}";
}

public static class TestData
{
    /// <summary>Prefix marking accounts owned by the test suite; only these are ever swept.</summary>
    public const string TestUserPrefix = "t-";

    /// <summary>Collision-free name for parallel runs, e.g. "repo-3f9a1c2b".</summary>
    public static string UniqueName(string prefix) => $"{prefix}-{Guid.NewGuid().ToString("N")[..8]}";

    public static string RandomPassword() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)).Replace('+', 'x').Replace('/', 'y');
}
