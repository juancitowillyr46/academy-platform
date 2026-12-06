using Xunit;

namespace AcademyPlatform.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class SecretKeyRulesTests
{
    // [Arq] HU-01.12 criterion 8: the Supabase secret key appears only in the accounts adapter and its options.
    [Fact]
    public void Secret_key_is_used_only_by_the_accounts_adapter()
    {
        var violations = SecretKeyRules.Validate(Path.Combine(ProjectGraph.ApiRoot, "src"));
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    // [Arq] The rule detects the option, the old key name and a pasted key.
    [Theory]
    [InlineData("string key = options.SecretKey;")]
    [InlineData("\"SecretKey\": \"x\"")]
    [InlineData("// uses the service_role key")]
    [InlineData("\"Key\": \"sb_secret_abc\"")]
    public void Rule_reports_each_reference(string line) =>
        Assert.Single(SecretKeyRules.ValidateSource("Feature.cs", [line]));

    // [Arq] HU-01.13 criterion 3: the rule also checks the files of the invitation page.
    [Theory]
    [InlineData("app.js", "const key = 'sb_secret_abc';")]
    [InlineData("index.html", "<meta name=\"key\" content=\"sb_secret_abc\">")]
    [InlineData("app.css", "/* service_role */")]
    public void Rule_checks_the_page_files(string file, string line)
    {
        string root = Directory.CreateTempSubdirectory("secret-key-rules").FullName;
        try
        {
            File.WriteAllText(Path.Combine(root, file), line);
            Assert.Single(SecretKeyRules.Validate(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
