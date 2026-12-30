using GiteaTests.Config;

namespace GiteaTests.UnitTests;

/// <summary>Setting values survive being pasted between shells, editors and operating systems.</summary>
[TestFixture]
[Category("Unit")]
public class SettingsParsingTests  // [[N26]]
{
    [TestCase("  http://h:3000  ", "http://h:3000")]
    [TestCase("\"http://h:3000\"", "http://h:3000")]
    [TestCase("'secret value'", "secret value")]
    [TestCase("abc\r", "abc")]
    [TestCase("\u200Babc\uFEFF", "abc")]
    [TestCase("a\"b", "a\"b")]
    [TestCase("\"abc'", "\"abc'")]
    public void Clean_strips_paste_artifacts(string raw, string expected) =>
        Assert.That(SettingText.Clean(raw), Is.EqualTo(expected));

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase("\"\"")]
    [TestCase("\r")]
    public void Clean_treats_blank_as_unset(string? raw) =>
        Assert.That(SettingText.Clean(raw), Is.Null);

    [TestCase("http://h:3000", "http://h:3000/")]
    [TestCase("http://h:3000/", "http://h:3000/")]
    [TestCase("http://h:3000//", "http://h:3000/")]
    [TestCase("HTTP://H:3000", "http://h:3000/")]
    [TestCase("https://h/gitea?x=1#top", "https://h/gitea/")]
    public void Base_url_is_normalised(string value, string expected) =>
        Assert.That(SettingText.ParseBaseUrl("GITEA_URL", value, "test").ToString(), Is.EqualTo(expected));

    [TestCase("localhost:3000")]
    [TestCase("h:3000")]
    [TestCase("ftp://h:3000")]
    [TestCase(@"C:\dev\gitea")]
    [TestCase("/dev/gitea")]
    [TestCase("http//h:3000")]
    public void Invalid_base_url_names_the_variable(string value) =>
        Assert.That(() => SettingText.ParseBaseUrl("GITEA_URL", value, "the environment"),
            Throws.InvalidOperationException.With.Message.Contains("GITEA_URL").And.Message.Contains(value));

    [Test]
    public void Dot_env_lines_tolerate_CRLF_comments_and_quotes()
    {
        var parsed = DotEnvFile.Parse([
            "# comment\r",
            "GITEA_URL=http://h:3000   # remote host\r",
            "QUOTED=\"value # not a comment\"\r",
            "  SPACED = x  ",
            "EMPTY=",
            "NOEQUALS",
        ]);

        Assert.That(parsed, Is.EquivalentTo(new Dictionary<string, string>
        {
            ["GITEA_URL"] = "http://h:3000",
            ["QUOTED"] = "value # not a comment",
            ["SPACED"] = "x",
        }));
    }
}
