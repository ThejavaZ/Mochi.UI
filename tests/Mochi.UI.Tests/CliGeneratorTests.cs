using Mochi.CLI;

namespace Mochi.UI.Tests;

[Collection("CliCurrentDirectory")]
public sealed class CliGeneratorTests
{
    [Theory]
    [InlineData("make:viewmodel", new[] { "make:vm", "mvm" })]
    [InlineData("make:page", new[] { "mp" })]
    [InlineData("make:component", new[] { "mco" })]
    [InlineData("make:model", new[] { "mm" })]
    public void generators_register_expected_aliases_and_output_option(
        string commandName,
        string[] expectedAliases)
    {
        var root = CliCommands.Create();
        Assert.NotNull(root);

        var command = root.Subcommands.FirstOrDefault(c => c.Name == commandName);
        Assert.NotNull(command);

        foreach (var alias in expectedAliases)
        {
            Assert.Contains(alias, command.Aliases);
        }

        Assert.Contains(command.Options, o => o.Name == "--output");
        var aliases = command.Options.SelectMany(o => o.Aliases).ToArray();
        Assert.Contains("-o", aliases);
    }

    [Fact]
    public void build_namespace_derives_from_project_and_output_folder()
    {
        Assert.Equal("MyApp.Models", GeneratorService.BuildNamespace("MyApp", "Models"));
        Assert.Equal(
            "MyApp.ViewModels.Users",
            GeneratorService.BuildNamespace("MyApp", "ViewModels/Users"));
        Assert.Equal("My_App.Pages", GeneratorService.BuildNamespace("My-App", "Pages"));
    }

    [Fact]
    public void make_model_creates_plain_record_with_namespace()
    {
        var dir = CreateTempProject("MyApp");
        try
        {
            var code = GeneratorService.Generate(
                GeneratorKind.Model, "User", null, dir);

            Assert.Equal(GeneratorService.Success, code);
            var file = Path.Combine(dir, "Models", "User.cs");
            Assert.True(File.Exists(file));

            var content = File.ReadAllText(file);
            Assert.Contains("namespace MyApp.Models;", content);
            Assert.Contains("public sealed record User;", content);
            Assert.DoesNotContain("EntityFramework", content);
            Assert.DoesNotContain("[Table]", content);
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void output_option_creates_custom_folder_and_namespace()
    {
        var dir = CreateTempProject("MyApp");
        try
        {
            var code = GeneratorService.Generate(
                GeneratorKind.ViewModel,
                "UserViewModel",
                "ViewModels/Users",
                dir);

            Assert.Equal(GeneratorService.Success, code);
            var file = Path.Combine(dir, "ViewModels", "Users", "UserViewModel.cs");
            Assert.True(File.Exists(file));
            Assert.Contains(
                "namespace MyApp.ViewModels.Users;",
                File.ReadAllText(file));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void existing_file_is_never_overwritten()
    {
        var dir = CreateTempProject("MyApp");
        try
        {
            var file = Path.Combine(dir, "Pages", "Home.cs");
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, "// original content");

            var code = GeneratorService.Generate(
                GeneratorKind.Page, "Home", null, dir);

            Assert.Equal(GeneratorService.Failure, code);
            Assert.Equal("// original content", File.ReadAllText(file));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void invalid_identifier_fails()
    {
        var dir = CreateTempProject("MyApp");
        try
        {
            Assert.Equal(
                GeneratorService.Failure,
                GeneratorService.Generate(GeneratorKind.Model, "my-model", null, dir));
            Assert.False(File.Exists(Path.Combine(dir, "Models", "my-model.cs")));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    private static string CreateTempProject(string name)
    {
        var root = Path.Combine(Path.GetTempPath(), "mochi-cli-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        File.WriteAllText(
            Path.Combine(root, $"{name}.csproj"),
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>");
        return root;
    }
}
