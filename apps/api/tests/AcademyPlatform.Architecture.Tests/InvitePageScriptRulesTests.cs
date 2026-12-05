using Xunit;

namespace AcademyPlatform.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class InvitePageScriptRulesTests
{
    // [Arq] HU-01.13 criterion 3: the page script uses no browser storage, no HTML injection and no eval.
    [Fact]
    public void Invitation_page_script_follows_the_rules()
    {
        Assert.True(File.Exists(InvitePageScriptRules.ScriptPath), InvitePageScriptRules.ScriptPath);
        var violations = InvitePageScriptRules.ValidateSource("app.js", File.ReadAllLines(InvitePageScriptRules.ScriptPath)).ToList();
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    // [Arq] The rule detects each forbidden API.
    [Theory]
    [InlineData("localStorage.setItem('t', token);")]
    [InlineData("sessionStorage.token = token;")]
    [InlineData("document.cookie = 'a=b';")]
    [InlineData("el.innerHTML = name;")]
    [InlineData("el.outerHTML = name;")]
    [InlineData("el.insertAdjacentHTML('beforeend', name);")]
    [InlineData("document.write(name);")]
    [InlineData("eval(code);")]
    [InlineData("new Function(code)();")]
    public void Rule_reports_each_forbidden_api(string line) =>
        Assert.Single(InvitePageScriptRules.ValidateSource("app.js", [line]));
}
