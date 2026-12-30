using Mochi.CLI;

namespace Mochi.UI.Tests;

[Collection("CliCurrentDirectory")]
public sealed class CliVersionTests
{
    [Fact]
    public void version_resolver_returns_a_semver_without_a_commit_suffix()
    {
        var version = VersionResolver.Current;

        Assert.Matches(
            @"^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?$",
            version);
    }

    [Fact]
    public void project_name_validator_accepts_csharp_identifiers()
    {
        Assert.True(ProjectNameValidator.IsValidCSharpIdentifier("CounterPage"));
        Assert.True(ProjectNameValidator.IsValidCSharpIdentifier("_Settings2"));
    }

    [Fact]
    public void project_name_validator_rejects_names_that_cannot_be_types()
    {
        Assert.False(ProjectNameValidator.IsValidCSharpIdentifier("my-page"));
        Assert.False(ProjectNameValidator.IsValidCSharpIdentifier("2Page"));
        Assert.False(ProjectNameValidator.IsValidCSharpIdentifier(""));
    }
}
