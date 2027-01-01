using Mochi.CLI;

namespace Mochi.UI.Tests;

/// <summary>
/// End-to-end CLI regression: drives the real command tree (no local swaps)
/// to verify project creation, generation, namespaces and non-overwrite.
/// </summary>
[Collection("CliCurrentDirectory")]
public sealed class CliEndToEndTests : IDisposable
{
    private readonly string _originalDirectory = Directory.GetCurrentDirectory();
    private readonly string _root =
        Path.Combine(Path.GetTempPath(), "mochi-e2e", Guid.NewGuid().ToString("N"));

    public CliEndToEndTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        Directory.SetCurrentDirectory(_originalDirectory);
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, true);
        }
    }

    [Fact]
    public async Task new_and_make_commands_produce_a_buildable_structure()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();

        var parse = root.Parse(
            ["new", "E2EApp", "--template", "counter", "--theme", "system"]);
        var newExit = await parse.InvokeAsync();

        Assert.True(newExit == 0, "mochi new failed");

        var appDir = Path.Combine(_root, "E2EApp");
        Assert.True(File.Exists(Path.Combine(appDir, "E2EApp.csproj")));
        Assert.True(File.Exists(Path.Combine(appDir, "README.md")));
        Assert.True(File.Exists(Path.Combine(appDir, "MainWindow.cs")));
        Assert.True(File.Exists(Path.Combine(appDir, RouteRegistry.FileName)));
        Assert.True(File.Exists(Path.Combine(appDir, "Assets", "Localization", "Strings.resx")));
        Assert.True(File.Exists(Path.Combine(appDir, "Assets", "Localization", "Strings.cs")));
        Assert.True(Directory.Exists(Path.Combine(appDir, "Services")));
        Assert.True(File.Exists(Path.Combine(appDir, "Pages", "CounterPage.cs")));
        Assert.True(File.Exists(Path.Combine(appDir, "Pages", "SettingsPage.cs")));

        var csproj = File.ReadAllText(Path.Combine(appDir, "E2EApp.csproj"));
        Assert.Contains($"Version=\"{VersionResolver.Current}\"", csproj);
        Assert.Contains("Assets\\**\\*", csproj);
        Assert.Contains(".UseTheme(ThemeMode.System)", File.ReadAllText(Path.Combine(appDir, "Program.cs")));
        Assert.Contains("namespace E2EApp;", File.ReadAllText(Path.Combine(appDir, "MainWindow.cs")));
        Assert.Contains("namespace E2EApp.Pages;", File.ReadAllText(Path.Combine(appDir, "Pages", "CounterPage.cs")));

        var routesFile = Path.Combine(appDir, RouteRegistry.FileName);
        var initialRoutes = File.ReadAllText(routesFile);
        Assert.Contains("NavigationService.Register<CounterPage>(\"/counter\");", initialRoutes);
        Assert.Contains("NavigationService.Register<SettingsPage>(\"/settings\");", initialRoutes);
        Assert.Contains("NavigationService.BuildCurrent()", File.ReadAllText(Path.Combine(appDir, "MainWindow.cs")));
        Assert.Contains("NavigationService.Start(\"/counter\")", File.ReadAllText(Path.Combine(appDir, "MainWindow.cs")));

        Directory.SetCurrentDirectory(appDir);

        Assert.Equal(0, await root.Parse(
            ["make:vm", "UserViewModel", "-o", "ViewModels/Users"]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["mm", "User"]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["mp", "Home"]).InvokeAsync());

        Assert.Contains(
            "namespace E2EApp.ViewModels.Users;",
            File.ReadAllText(Path.Combine(appDir, "ViewModels", "Users", "UserViewModel.cs")));
        Assert.Contains(
            "namespace E2EApp.Models;",
            File.ReadAllText(Path.Combine(appDir, "Models", "User.cs")));
        Assert.Contains(
            "namespace E2EApp.Pages;",
            File.ReadAllText(Path.Combine(appDir, "Pages", "Home.cs")));
        var updatedRoutes = File.ReadAllText(routesFile);
        Assert.True(
            updatedRoutes.Contains("NavigationService.Register<Home>(\"/home\");"),
            $"Routes.cs content:\n{updatedRoutes}");
        Assert.Contains("NavigationService.Register<CounterPage>(\"/counter\");", updatedRoutes);

        // Never overwrite an existing file and return a non-zero exit code.
        var homeFile = Path.Combine(appDir, "Pages", "Home.cs");
        var content = File.ReadAllText(homeFile);
        var repeatExit = await root.Parse(["mp", "Home"]).InvokeAsync();
        Assert.NotEqual(0, repeatExit);
        Assert.Equal(content, File.ReadAllText(homeFile));
    }

    [Fact]
    public async Task extra_commands_run_without_errors()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();

        Assert.Equal(0, await root.Parse(["new", "InspectApp"]).InvokeAsync());
        Directory.SetCurrentDirectory(Path.Combine(_root, "InspectApp"));

        Assert.Equal(0, await root.Parse(["list"]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["tree"]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["analyze", "--layout"]).InvokeAsync());
    }

    [Fact]
    public async Task service_resource_and_asset_commands_work_end_to_end()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();
        Assert.Equal(0, await root.Parse(["new", "AssetsApp"]).InvokeAsync());

        var appDir = Path.Combine(_root, "AssetsApp");
        Directory.SetCurrentDirectory(appDir);

        Assert.Equal(0, await root.Parse(["ms", "ApiService"]).InvokeAsync());
        Assert.True(File.Exists(Path.Combine(appDir, "Services", "ApiService.cs")));
        Assert.Contains(
            "HttpClient",
            File.ReadAllText(Path.Combine(appDir, "Services", "ApiService.cs")));

        Assert.Equal(
            0,
            await root.Parse(["make:service", "AuthService", "--interface"]).InvokeAsync());
        Assert.True(File.Exists(Path.Combine(appDir, "Services", "IAuthService.cs")));

        Assert.NotEqual(0, await root.Parse(["ms", "ApiService"]).InvokeAsync());

        Assert.Equal(0, await root.Parse(["mr", "Messages"]).InvokeAsync());
        Assert.True(File.Exists(
            Path.Combine(appDir, "Assets", "Localization", "Messages.resx")));

        Assert.Equal(0, await root.Parse(["assets"]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["info"]).InvokeAsync());

        File.WriteAllText(
            Path.Combine(appDir, "MissingRef.cs"),
            """using static Mochi.UI.Controls.Widgets; class MissingRef { void Build() { var x = Image("Assets/Images/missing.png"); } }""");
        Assert.NotEqual(0, await root.Parse(["assets"]).InvokeAsync());
    }

    [Fact]
    public async Task new_supports_output_directory_and_resource_options()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();

        Assert.Equal(
            0,
            await root.Parse(["new", "NestedApp", "-o", "apps/client", "--sln"]).InvokeAsync());
        Assert.True(File.Exists(Path.Combine(_root, "apps", "client", "NestedApp", "NestedApp.csproj")));
        Assert.True(File.Exists(Path.Combine(_root, "apps", "client", "NestedApp.slnx")));
        Assert.Contains(
            "NestedApp/NestedApp.csproj",
            File.ReadAllText(Path.Combine(_root, "apps", "client", "NestedApp.slnx")));

        Directory.SetCurrentDirectory(Path.Combine(_root, "apps", "client", "NestedApp"));
        Assert.Equal(
            0,
            await root.Parse(["make:strings", "Labels", "-o", "Assets/Localization/Ui"]).InvokeAsync());
        Assert.True(File.Exists(
            Path.Combine(_root, "apps", "client", "NestedApp", "Assets", "Localization", "Ui", "Labels.resx")));
    }

    [Fact]
    public async Task update_and_frontend_generators_work_with_project_options()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();
        Assert.Equal(0, await root.Parse(["new", "ToolApp"]).InvokeAsync());
        var project = Path.Combine(_root, "ToolApp", "ToolApp.csproj");
        Directory.SetCurrentDirectory(_root);

        var csproj = File.ReadAllText(project);
        File.WriteAllText(
            project,
            csproj.Replace($"Version=\"{VersionResolver.Current}\"", "Version=\"0.0.0\""));
        Assert.Equal(0, await root.Parse(["update", "-p", project, "--dry-run"]).InvokeAsync());
        Assert.Contains("Version=\"0.0.0\"", File.ReadAllText(project));
        Assert.Equal(0, await root.Parse(["update", "-p", project]).InvokeAsync());
        Assert.Contains($"Version=\"{VersionResolver.Current}\"", File.ReadAllText(project));

        var dir = Path.GetDirectoryName(project)!;
        Assert.Equal(0, await root.Parse(["mreq", "CreateStudentRequest", "-p", project]).InvokeAsync());
        Assert.Contains(
            "Mochi.UI.MVVM.Validator",
            File.ReadAllText(Path.Combine(dir, "Models", "CreateStudentRequest.cs")));

        Assert.Equal(
            0,
            await root.Parse(["me", "Shift", "--values", "Morning,Afternoon", "--flags", "-p", project])
                .InvokeAsync());
        Assert.Contains(
            "[System.Flags]",
            File.ReadAllText(Path.Combine(dir, "Models", "Shift.cs")));

        Assert.Equal(0, await root.Parse(["mcfg", "ApiOptions", "-p", project]).InvokeAsync());
        Assert.True(File.Exists(Path.Combine(dir, "Configuration", "ApiOptions.cs")));

        Assert.Equal(0, await root.Parse(["routes", "-p", project]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["make:page", "DryRunPage", "-p", project, "--dry-run"]).InvokeAsync());
        Assert.False(File.Exists(Path.Combine(dir, "Pages", "DryRunPage.cs")));
    }

    [Fact]
    public async Task architecture_presets_shape_project_and_generators()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();

        Assert.Equal(
            1,
            await root.Parse(["new", "BadApp", "--architecture", "unknown"]).InvokeAsync());

        Assert.Equal(
            0,
            await root.Parse(["new", "FeatureApp", "-t", "counter", "-a", "feature-based", "--dry-run"])
                .InvokeAsync());
        Assert.False(Directory.Exists(Path.Combine(_root, "FeatureApp")));

        Assert.Equal(
            0,
            await root.Parse(["new", "FeatureApp", "-t", "counter", "-a", "feature-based"])
                .InvokeAsync());
        var featureDir = Path.Combine(_root, "FeatureApp");
        Assert.Contains(
            "<MochiArchitecture>feature-based</MochiArchitecture>",
            File.ReadAllText(Path.Combine(featureDir, "FeatureApp.csproj")));
        Assert.True(Directory.Exists(Path.Combine(featureDir, "Components", "Layouts")));
        Assert.True(Directory.Exists(Path.Combine(featureDir, "Features", "Counter", "Pages")));
        Assert.True(File.Exists(Path.Combine(featureDir, "Configuration", "DependencyInjection.cs")));
        Assert.Contains(
            "FeatureApp.Features.Counter.Pages",
            File.ReadAllText(Path.Combine(featureDir, "Routes.cs")));

        Directory.SetCurrentDirectory(featureDir);
        Assert.Equal(0, await root.Parse(["mp", "AssetsPage", "-f", "Assets"]).InvokeAsync());
        Assert.Equal(0, await root.Parse(["ms", "AssetsService", "-f", "Assets"]).InvokeAsync());
        Assert.True(File.Exists(Path.Combine(featureDir, "Features", "Assets", "Pages", "AssetsPage.cs")));
        Assert.True(File.Exists(Path.Combine(featureDir, "Features", "Assets", "Services", "AssetsService.cs")));
        Assert.Contains(
            "FeatureApp.Features.Assets.Pages",
            File.ReadAllText(Path.Combine(featureDir, "Routes.cs")));

        Directory.SetCurrentDirectory(_root);
        Assert.Equal(0, await root.Parse(["new", "CleanApp", "-a", "clean", "--with", "mvvm,forms"]).InvokeAsync());
        var cleanDir = Path.Combine(_root, "CleanApp");
        Assert.Contains(
            "<MochiArchitecture>clean</MochiArchitecture>",
            File.ReadAllText(Path.Combine(cleanDir, "CleanApp.csproj")));
        Assert.True(Directory.Exists(Path.Combine(cleanDir, "Core", "Results")));
        Assert.True(Directory.Exists(Path.Combine(cleanDir, "Infrastructure", "Database")));
    }

    [Fact]
    public async Task new_can_create_or_join_a_solution()
    {
        Directory.SetCurrentDirectory(_root);
        var root = CliCommands.Create();

        Assert.Equal(0, await root.Parse(["new", "WorkspaceApp", "--sln"]).InvokeAsync());
        var solution = Path.Combine(_root, "WorkspaceApp.slnx");
        Assert.True(File.Exists(solution));
        Assert.Contains(
            "WorkspaceApp/WorkspaceApp.csproj",
            File.ReadAllText(solution));

        Assert.Equal(
            0,
            await root.Parse(["new", "JoinedApp", "--solution", solution]).InvokeAsync());
        Assert.Contains(
            "JoinedApp/JoinedApp.csproj",
            File.ReadAllText(solution));

        Assert.Equal(
            1,
            await root.Parse(
                ["new", "InvalidApp", "--sln", "--solution", solution]).InvokeAsync());
        Assert.False(Directory.Exists(Path.Combine(_root, "InvalidApp")));
    }
}
