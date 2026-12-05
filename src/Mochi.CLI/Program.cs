using System.CommandLine;
using System.Diagnostics;

var rootCommand = new RootCommand("Mochi CLI - Cross-platform declarative UI framework for .NET");

// ── mochi version ──────────────────────────────────────────────
var versionCommand = new Command("version", "Show Mochi version");
versionCommand.SetAction(_ =>
{
    Console.WriteLine("Mochi CLI 0.1.0");
    Console.WriteLine(".NET " + Environment.Version);
});
rootCommand.Subcommands.Add(versionCommand);

// ── mochi doctor ───────────────────────────────────────────────
var doctorCommand = new Command("doctor", "Diagnose your environment");
doctorCommand.SetAction(_ =>
{
    Console.WriteLine();
    Console.WriteLine("  Mochi Environment Check");
    Console.WriteLine("  =======================");
    Console.WriteLine();

    var checks = new List<(string Name, bool Ok, string Detail)>();

    var dotnetVersion = Environment.Version;
    checks.Add((".NET SDK", dotnetVersion.Major >= 10,
        dotnetVersion.ToString()));

    var dotnetAvailable = RunCommand("dotnet", "--version", out var dotnetOutput);
    checks.Add(("dotnet CLI", dotnetAvailable,
        dotnetAvailable ? dotnetOutput.Trim() : "not found"));

    var gitAvailable = RunCommand("git", "--version", out var gitOutput);
    checks.Add(("Git", gitAvailable,
        gitAvailable ? gitOutput.Trim().Replace("git version ", "") : "not found"));

    foreach (var (name, ok, detail) in checks)
    {
        var status = ok ? "  OK" : " FAIL";
        Console.WriteLine($"  [{status}] {name,-15} {detail}");
    }

    var passed = checks.Count(c => c.Ok);
    var failed = checks.Count - passed;
    Console.WriteLine();
    Console.WriteLine($"  {passed} passed, {failed} failed.");
    Console.WriteLine();
});
rootCommand.Subcommands.Add(doctorCommand);

// ── mochi create ───────────────────────────────────────────────
var createCommand = new Command("create", "Create a new Mochi project");
var createNameArg = new Argument<string>("name");
createCommand.Arguments.Add(createNameArg);
var createTemplateOption = new Option<string>(
    "--template", ["-t"]);
createTemplateOption.DefaultValueFactory = _ => "counter";
createCommand.Options.Add(createTemplateOption);

createCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(createNameArg)!;
    var template = parseResult.GetValue(createTemplateOption) ?? "counter";

    Console.WriteLine($"Creating '{name}' from template '{template}'...");

    var dir = Path.Combine(Directory.GetCurrentDirectory(), name);
    if (Directory.Exists(dir))
    {
        Console.Error.WriteLine($"  Directory '{name}' already exists.");
        return;
    }

    Directory.CreateDirectory(dir);

    var csproj = $"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
            <ImplicitUsings>enable</ImplicitUsings>
            <Nullable>enable</Nullable>
          </PropertyGroup>
          <ItemGroup>
            <ProjectReference Include="..\..\..\src\Mochi.UI.Core\Mochi.UI.Core.csproj" />
            <ProjectReference Include="..\..\..\src\Mochi.UI.Runtime\Mochi.UI.Runtime.csproj" />
            <ProjectReference Include="..\..\..\src\Mochi.UI.Controls\Mochi.UI.Controls.csproj" />
            <ProjectReference Include="..\..\..\src\Mochi.UI.Hosting.Avalonia\Mochi.UI.Hosting.Avalonia.csproj" />
            <PackageReference Include="Avalonia.Desktop" Version="12.2.1" />
          </ItemGroup>
        </Project>
        """;
    File.WriteAllText(Path.Combine(dir, $"{name}.csproj"), csproj);

    var programContent = template switch
    {
        "counter" => CounterTemplate(),
        "dashboard" => DashboardTemplate(),
        _ => MinimalTemplate()
    };
    File.WriteAllText(Path.Combine(dir, "Program.cs"), programContent);

    Console.WriteLine();
    Console.WriteLine($"  Created {name}/");
    Console.WriteLine($"    {name}.csproj");
    Console.WriteLine("    Program.cs");
    Console.WriteLine();
    Console.WriteLine("Next steps:");
    Console.WriteLine($"  cd {name}");
    Console.WriteLine("  dotnet run");
    Console.WriteLine();
});
rootCommand.Subcommands.Add(createCommand);

// ── mochi run ──────────────────────────────────────────────────
var runCommand = new Command("run", "Run the current Mochi project");
runCommand.SetAction(_ =>
{
    var project = FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found. Run 'mochi create' first.");
        return;
    }

    Console.WriteLine($"Running {Path.GetFileName(project)}...");
    Console.WriteLine();
    RunProcess("dotnet", $"run --project \"{project}\"");
});
rootCommand.Subcommands.Add(runCommand);

// ── mochi dev ──────────────────────────────────────────────────
var devCommand = new Command("dev", "Run with hot reload");
var devProjectOption = new Option<string>(
    "--project", ["-p"]);
devCommand.Options.Add(devProjectOption);

devCommand.SetAction(parseResult =>
{
    var project = parseResult.GetValue(devProjectOption) ?? FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found. Run 'mochi create' first.");
        return;
    }

    var projectName = Path.GetFileNameWithoutExtension(project);

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  ┌─────────────────────────────────┐");
    Console.WriteLine("  │  Mochi Dev — Hot Reload         │");
    Console.WriteLine("  └─────────────────────────────────┘");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine($"  Project:  {projectName}");
    Console.WriteLine($"  Watching: {Path.GetDirectoryName(project)}");
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  Editing files will trigger a rebuild.");
    Console.WriteLine("  Press Ctrl+C to stop.");
    Console.ResetColor();
    Console.WriteLine();

    // Use dotnet watch for file watching + hot reload
    var psi = new ProcessStartInfo("dotnet", $"watch run --project \"{project}\"")
    {
        UseShellExecute = false,
        RedirectStandardOutput = false,
        RedirectStandardError = false
    };

    using var process = Process.Start(psi);
    if (process is null)
    {
        Console.Error.WriteLine("  Failed to start dotnet watch.");
        return;
    }

    // Print Mochi-styled output
    var startTime = DateTime.Now;
    process.OutputDataReceived += (_, e) =>
    {
        if (e.Data is null) return;
        var elapsed = (DateTime.Now - startTime).TotalSeconds;

        if (e.Data.Contains("Build succeeded") ||
            e.Data.Contains("Build started"))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [{elapsed:F1}s] {e.Data.Trim()}");
            Console.ResetColor();
        }
        else if (e.Data.Contains("error") ||
                 e.Data.Contains("Error"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [{elapsed:F1}s] {e.Data.Trim()}");
            Console.ResetColor();
        }
        else if (e.Data.Contains("watch") ||
                 e.Data.Contains("Hot reload") ||
                 e.Data.Contains("Restarting"))
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  [{elapsed:F1}s] {e.Data.Trim()}");
            Console.ResetColor();
        }
        else if (!string.IsNullOrWhiteSpace(e.Data))
        {
            Console.WriteLine($"  {e.Data}");
        }
    };

    process.WaitForExit();
});
rootCommand.Subcommands.Add(devCommand);

// ── mochi build ────────────────────────────────────────────────
var buildCommand = new Command("build", "Build the current Mochi project");
var buildConfigOption = new Option<string>(
    "--configuration", ["-c"]);
buildConfigOption.DefaultValueFactory = _ => "Debug";
buildCommand.Options.Add(buildConfigOption);

buildCommand.SetAction(parseResult =>
{
    var config = parseResult.GetValue(buildConfigOption) ?? "Debug";
    var project = FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found. Run 'mochi create' first.");
        return;
    }

    Console.WriteLine($"Building {Path.GetFileName(project)} ({config})...");
    RunProcess("dotnet", $"build \"{project}\" --configuration {config}");
});
rootCommand.Subcommands.Add(buildCommand);

// ── mochi test ─────────────────────────────────────────────────
var testCommand = new Command("test", "Run tests in the current solution");
testCommand.SetAction(_ =>
{
    var solution = FindSolution();
    if (solution is null)
    {
        Console.Error.WriteLine("  No solution found.");
        return;
    }

    Console.WriteLine($"Running tests in {Path.GetFileName(solution)}...");
    RunProcess("dotnet", $"test \"{solution}\"");
});
rootCommand.Subcommands.Add(testCommand);

// ── Helpers ────────────────────────────────────────────────────
string? FindProject()
{
    var dir = Directory.GetCurrentDirectory();
    while (dir is not null)
    {
        var csproj = Directory.GetFiles(dir, "*.csproj").FirstOrDefault();
        if (csproj is not null) return csproj;
        dir = Path.GetDirectoryName(dir);
    }
    return null;
}

string? FindSolution()
{
    var dir = Directory.GetCurrentDirectory();
    while (dir is not null)
    {
        var slnx = Directory.GetFiles(dir, "*.slnx").FirstOrDefault();
        if (slnx is not null) return slnx;
        var sln = Directory.GetFiles(dir, "*.sln").FirstOrDefault();
        if (sln is not null) return sln;
        dir = Path.GetDirectoryName(dir);
    }
    return null;
}

bool RunCommand(string command, string args, out string output)
{
    try
    {
        var psi = new ProcessStartInfo(command, args)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var process = Process.Start(psi);
        if (process is null) { output = ""; return false; }
        output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        return process.ExitCode == 0;
    }
    catch
    {
        output = "";
        return false;
    }
}

void RunProcess(string command, string args)
{
    var psi = new ProcessStartInfo(command, args)
    {
        UseShellExecute = false
    };
    using var process = Process.Start(psi);
    process?.WaitForExit();
}

string MinimalTemplate() => """
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Hosting.Avalonia;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    MochiApplication.Create()
        .UseTheme(ThemeData.Dark)
        .Run<AppPage>();

    public sealed class AppPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty
                    .FillMaxSize()
                    .Center(),
                Text("Hello from Mochi!"));
    }
    """;

string CounterTemplate() => """
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Hosting.Avalonia;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    MochiApplication.Create()
        .UseTheme(ThemeData.Dark)
        .Run<CounterPage>();

    public sealed class CounterPage : Component
    {
        public override Widget Build()
        {
            var count = UseState(0);

            return Column(
                Modifier.Empty
                    .FillMaxSize()
                    .Padding(24)
                    .Center(),
                Text($"Count: {count.Value}", 28),
                Button("Increment", () => count.Value++));
        }
    }
    """;

string DashboardTemplate() => """
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Hosting.Avalonia;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    MochiApplication.Create()
        .UseTheme(ThemeData.Dark)
        .UseWindow(options => options.Title = "Dashboard")
        .Run<DashboardPage>();

    public sealed class DashboardPage : Component
    {
        public override Widget Build() =>
            Scaffold(
                appBar: AppBar("Dashboard"),
                body: Column(
                    Modifier.Empty.Padding(24),
                    Text("Welcome!", 28),
                    Card(
                        Text("Getting started", 18),
                        Divider(),
                        Text("Edit Program.cs to build your app.", 14))),
                bottomBar: AdaptiveNavigation(
                    0,
                    700,
                    null,
                    "Home",
                    "Settings"));
    }
    """;

return await rootCommand.Parse(args).InvokeAsync();
