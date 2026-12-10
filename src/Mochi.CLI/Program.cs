using System.CommandLine;
using System.Diagnostics;

var rootCommand = new RootCommand("Mochi CLI - Cross-platform declarative UI framework for .NET");

// ── mochi version ──────────────────────────────────────────────
var versionCommand = new Command("version", "Show Mochi version");
versionCommand.SetAction(_ =>
{
    PrintLogo("0.1.0");
    PaintLine("  Mochi CLI v0.1.0", ConsoleColor.White);
    PaintLine($"  .NET {Environment.Version}", ConsoleColor.Gray);
    Console.WriteLine();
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
    CreateProject(name, template);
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
var devProjectOption = new Option<string>("--project", ["-p"]);
var devNoHotReloadOption = new Option<bool>("--no-hot-reload");
devCommand.Options.Add(devProjectOption);
devCommand.Options.Add(devNoHotReloadOption);

devCommand.SetAction(parseResult =>
{
    var project = parseResult.GetValue(devProjectOption) ?? FindProject();
    var noHotReload = parseResult.GetValue(devNoHotReloadOption);

    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found. Run 'mochi create' first.");
        return;
    }

    var projectName = Path.GetFileNameWithoutExtension(project);
    var projectDir = Path.GetDirectoryName(project)!;

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  ╔══════════════════════════════════╗");
    Console.WriteLine("  ║       Mochi Dev — Hot Reload     ║");
    Console.WriteLine("  ╚══════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine($"  Project:   {projectName}");
    Console.WriteLine($"  Directory: {projectDir}");
    Console.WriteLine($"  Mode:      {(noHotReload ? "Run only" : "Hot Reload")}");
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  Commands:");
    Console.WriteLine("    Ctrl+C     Stop");
    if (!noHotReload)
    {
        Console.WriteLine("    Ctrl+R     Restart app");
        Console.WriteLine("    Ctrl+Shift+R  Restart without rebuild");
    }
    Console.ResetColor();
    Console.WriteLine();

    var args = noHotReload
        ? $"run --project \"{project}\""
        : $"watch run --project \"{project}\"";

    var psi = new ProcessStartInfo("dotnet", args)
    {
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true
    };

    // Enable hot reload server in the app
    if (!noHotReload)
    {
        psi.EnvironmentVariables["MOCHI_HOT_RELOAD"] = "1";
    }

    using var process = Process.Start(psi);
    if (process is null)
    {
        Console.Error.WriteLine("  Failed to start dotnet watch.");
        return;
    }

    var startTime = DateTime.Now;
    var buildCount = 0;
    var errorCount = 0;

    void WriteLine(string text, ConsoleColor color)
    {
        var elapsed = (DateTime.Now - startTime).TotalSeconds;
        Console.ForegroundColor = color;
        Console.WriteLine($"  [{elapsed:F1}s] {text}");
        Console.ResetColor();
    }

    process.OutputDataReceived += (_, e) =>
    {
        if (e.Data is null) return;
        var line = e.Data.Trim();

        if (string.IsNullOrWhiteSpace(line)) return;

        if (line.Contains("Build succeeded") || line.Contains("Build started"))
        {
            buildCount++;
            WriteLine($"Build #{buildCount} ✓", ConsoleColor.Green);
        }
        else if (line.Contains("error CS") || line.Contains("error NU"))
        {
            errorCount++;
            WriteLine(line, ConsoleColor.Red);
        }
        else if (line.Contains("Hot reload") || line.Contains("hot reload"))
        {
            WriteLine("🔥 Hot reload applied", ConsoleColor.Cyan);
        }
        else if (line.Contains("Restarting") || line.Contains("restart"))
        {
            WriteLine("🔄 Restarting...", ConsoleColor.Yellow);
        }
        else if (line.Contains("watch") && line.Contains("Loaded"))
        {
            WriteLine(line, ConsoleColor.DarkGray);
        }
        else if (line.Contains("watch") || line.Contains("dotnet watch"))
        {
            // Skip noisy dotnet watch lines
        }
        else if (!string.IsNullOrWhiteSpace(line))
        {
            WriteLine(line, ConsoleColor.White);
        }
    };

    process.ErrorDataReceived += (_, e) =>
    {
        if (e.Data is null) return;
        var line = e.Data.Trim();
        if (!string.IsNullOrWhiteSpace(line))
        {
            WriteLine(line, ConsoleColor.Red);
        }
    };

    process.WaitForExit();

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"  Session: {buildCount} builds, {errorCount} errors");
    Console.ResetColor();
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

// ── mochi new (alias for create) ──────────────────────────────
var newCommand = new Command("new", "Alias for create");
var newNameArg = new Argument<string>("name");
newCommand.Arguments.Add(newNameArg);
var newTemplateOption = new Option<string>("--template", ["-t"]);
newTemplateOption.DefaultValueFactory = _ => "counter";
newCommand.Options.Add(newTemplateOption);

newCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(newNameArg)!;
    var template = parseResult.GetValue(newTemplateOption) ?? "counter";
    CreateProject(name, template);
});
rootCommand.Subcommands.Add(newCommand);

// ── mochi add ──────────────────────────────────────────────────
var addCommand = new Command("add", "Add a NuGet package dependency");
var addPackageArg = new Argument<string>("package");
addCommand.Arguments.Add(addPackageArg);
var addVersionOption = new Option<string>("--version", ["-v"]);
addCommand.Options.Add(addVersionOption);

addCommand.SetAction(parseResult =>
{
    var package = parseResult.GetValue(addPackageArg)!;
    var version = parseResult.GetValue(addVersionOption);

    var project = FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found.");
        return;
    }

    var args = version is not null
        ? $"add \"{project}\" package {package} --version {version}"
        : $"add \"{project}\" package {package}";

    Console.WriteLine($"Adding {package}...");
    RunProcess("dotnet", args);
});
rootCommand.Subcommands.Add(addCommand);

// ── mochi remove ───────────────────────────────────────────────
var removeCommand = new Command("remove", "Remove a NuGet package dependency");
var removePackageArg = new Argument<string>("package");
removeCommand.Arguments.Add(removePackageArg);

removeCommand.SetAction(parseResult =>
{
    var package = parseResult.GetValue(removePackageArg)!;
    var project = FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found.");
        return;
    }

    Console.WriteLine($"Removing {package}...");
    RunProcess("dotnet", $"remove \"{project}\" package {package}");
});
rootCommand.Subcommands.Add(removeCommand);

// ── mochi clean ────────────────────────────────────────────────
var cleanCommand = new Command("clean", "Clean build artifacts (bin/obj)");
cleanCommand.SetAction(_ =>
{
    var dir = Directory.GetCurrentDirectory();
    var cleaned = 0;

    foreach (var sub in Directory.GetDirectories(dir, "*", SearchOption.AllDirectories))
    {
        var name = Path.GetFileName(sub);
        if (name is "bin" or "obj")
        {
            try
            {
                Directory.Delete(sub, true);
                Console.WriteLine($"  Cleaned {sub}");
                cleaned++;
            }
            catch { /* ignore */ }
        }
    }

    Console.WriteLine();
    Console.WriteLine(cleaned > 0
        ? $"  Cleaned {cleaned} directories."
        : "  Nothing to clean.");
});
rootCommand.Subcommands.Add(cleanCommand);

// ── mochi make:component ──────────────────────────────────────
var makeComponentCommand = new Command("make:component", "Generate a new component");
var componentArg = new Argument<string>("name");
makeComponentCommand.Arguments.Add(componentArg);

makeComponentCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(componentArg)!;
    if (!TryGetProjectDir(out var baseDir)) return;

    var dir = Path.Combine(baseDir, "Components");
    Directory.CreateDirectory(dir);

    var filePath = Path.Combine(dir, $"{name}.cs");
    File.WriteAllText(filePath, ComponentTemplate(name));

    PaintLine($"  ✦ Created Components/{name}.cs", ConsoleColor.Green);
    PaintLine($"    Tip: use it from your page with {name}()", ConsoleColor.Gray);
});
rootCommand.Subcommands.Add(makeComponentCommand);

// ── mochi make:page ───────────────────────────────────────────
var makePageCommand = new Command("make:page", "Generate a new page");
var pageArg = new Argument<string>("name");
makePageCommand.Arguments.Add(pageArg);

makePageCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(pageArg)!;
    if (!TryGetProjectDir(out var baseDir)) return;

    var dir = Path.Combine(baseDir, "Pages");
    Directory.CreateDirectory(dir);

    var filePath = Path.Combine(dir, $"{name}.cs");
    File.WriteAllText(filePath, PageTemplate(name));

    PaintLine($"  ✦ Created Pages/{name}.cs", ConsoleColor.Green);
    PaintLine($"    Tip: run it with MochiApplication.Create().Run<{name}>()", ConsoleColor.Gray);
});
rootCommand.Subcommands.Add(makePageCommand);

// ── mochi make:viewmodel ──────────────────────────────────────
var makeVmCommand = new Command("make:viewmodel", "Generate a new ViewModel");
var vmArg = new Argument<string>("name");
makeVmCommand.Arguments.Add(vmArg);

makeVmCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(vmArg)!;
    if (!TryGetProjectDir(out var baseDir)) return;

    var dir = Path.Combine(baseDir, "ViewModels");
    Directory.CreateDirectory(dir);

    var filePath = Path.Combine(dir, $"{name}.cs");
    File.WriteAllText(filePath, ViewModelTemplate(name));

    PaintLine($"  ✦ Created ViewModels/{name}.cs", ConsoleColor.Green);
    PaintLine("    Uses [ObservableProperty] source generator (requires Mochi.UI.MVVM).", ConsoleColor.Gray);
});
rootCommand.Subcommands.Add(makeVmCommand);

// ── mochi analyze ──────────────────────────────────────────────
var analyzeCommand = new Command("analyze", "Run code analysis on the project");
analyzeCommand.SetAction(_ =>
{
    var project = FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found.");
        return;
    }

    Console.WriteLine("Running analysis...");
    RunProcess("dotnet", $"build \"{project}\" --verbosity normal 2>&1 | grep -i warning || true");
});
rootCommand.Subcommands.Add(analyzeCommand);

// ── mochi format ───────────────────────────────────────────────
var formatCommand = new Command("format", "Format code with dotnet format");
formatCommand.SetAction(_ =>
{
    var solution = FindSolution();
    if (solution is null)
    {
        Console.Error.WriteLine("  No solution found.");
        return;
    }

    Console.WriteLine("Formatting code...");
    RunProcess("dotnet", $"format \"{solution}\"");
});
rootCommand.Subcommands.Add(formatCommand);

// ── mochi publish ──────────────────────────────────────────────
var publishCommand = new Command("publish", "Pack and publish to NuGet");
var publishDryRunOption = new Option<bool>("--dry-run");
publishCommand.Options.Add(publishDryRunOption);

publishCommand.SetAction(parseResult =>
{
    var dryRun = parseResult.GetValue(publishDryRunOption);
    var solution = FindSolution();
    if (solution is null)
    {
        Console.Error.WriteLine("  No solution found.");
        return;
    }

    var outputDir = Path.Combine(Directory.GetCurrentDirectory(), "artifacts", "nuget");
    Directory.CreateDirectory(outputDir);

    Console.WriteLine($"Packing to {outputDir}...");
    RunProcess("dotnet", $"pack \"{solution}\" --configuration Release --output \"{outputDir}\"");

    if (dryRun)
    {
        Console.WriteLine();
        Console.WriteLine("Dry run complete. Packages in:");
        foreach (var f in Directory.GetFiles(outputDir, "*.nupkg"))
        {
            Console.WriteLine($"  {Path.GetFileName(f)}");
        }
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine("To publish, run:");
        Console.WriteLine($"  for p in {outputDir}/*.nupkg; do dotnet nuget push \"$p\" --source https://api.nuget.org/v3/index.json --skip-duplicate; done");
    }
});
rootCommand.Subcommands.Add(publishCommand);

// ── Helpers ────────────────────────────────────────────────────
void Paint(string text, ConsoleColor color)
{
    if (Console.IsOutputRedirected)
    {
        Console.Write(text);
        return;
    }

    Console.ForegroundColor = color;
    Console.Write(text);
    Console.ResetColor();
}

void PaintLine(string text, ConsoleColor color)
{
    Paint(text, color);
    Console.WriteLine();
}

void PrintLogo(string version)
{
    var outline = ConsoleColor.DarkMagenta;
    var face = ConsoleColor.Magenta;
    var dots = ConsoleColor.Cyan;
    var title = ConsoleColor.White;
    var muted = ConsoleColor.Gray;

    Console.WriteLine();
    PaintLine("      ·   ˚      ✦     ·   ˚", dots);
    PaintLine("  ╭──────────────────╮", outline);
    Paint("  │   ╭──╮    ╭──╮   │", face);
    PaintLine("   Mochi.UI", title);
    Paint("  │                    │", face);
    PaintLine($"   v{version} · Declarative UI for .NET", muted);
    Paint("  │  ╰────────────╯   │", face);
    PaintLine("   Pure C# · No XAML", muted);
    PaintLine("  ╰──────────────────╯", outline);
    PaintLine("   ˚      ·       ✦", dots);
    Console.WriteLine();
}

bool TryGetProjectDir(out string dir)
{
    var project = FindProject();
    if (project is null)
    {
        Console.Error.WriteLine("  No .csproj found. Run this inside a Mochi project.");
        dir = "";
        return false;
    }

    dir = Path.GetDirectoryName(project)!;
    return true;
}

void CreateProject(string name, string template)
{
    PrintLogo("0.1.0");
    PaintLine($"  Creating {name} from template '{template}'...", ConsoleColor.Gray);

    var dir = Path.Combine(Directory.GetCurrentDirectory(), name);
    if (Directory.Exists(dir))
    {
        PaintLine($"  ✗ Directory '{name}' already exists.", ConsoleColor.Red);
        Console.WriteLine();
        return;
    }

    Directory.CreateDirectory(dir);

    var csproj = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
            <ImplicitUsings>enable</ImplicitUsings>
            <Nullable>enable</Nullable>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="Mochi.UI.Core" Version="0.1.0" />
            <PackageReference Include="Mochi.UI.Runtime" Version="0.1.0" />
            <PackageReference Include="Mochi.UI.Controls" Version="0.1.0" />
            <PackageReference Include="Mochi.UI.Layout" Version="0.1.0" />
            <PackageReference Include="Mochi.UI.Navigation" Version="0.1.0" />
            <PackageReference Include="Mochi.UI.MVVM" Version="0.1.0" />
            <PackageReference Include="Mochi.UI.Hosting.Avalonia" Version="0.1.0" />
            <PackageReference Include="Avalonia.Desktop" Version="12.2.1" />
          </ItemGroup>
        </Project>
        """;
    File.WriteAllText(Path.Combine(dir, $"{name}.csproj"), csproj);

    // Structured architecture: bootstrap + Pages + Components + ViewModels
    var (pageName, pageContent) = template switch
    {
        "counter" => ("CounterPage", CounterPageTemplate()),
        "dashboard" => ("DashboardPage", DashboardPageTemplate()),
        _ => ("AppPage", AppPageTemplate())
    };

    File.WriteAllText(Path.Combine(dir, "Program.cs"), BootstrapTemplate(name, pageName));

    Directory.CreateDirectory(Path.Combine(dir, "Pages"));
    File.WriteAllText(Path.Combine(dir, "Pages", $"{pageName}.cs"), pageContent);

    Directory.CreateDirectory(Path.Combine(dir, "Components"));
    Directory.CreateDirectory(Path.Combine(dir, "ViewModels"));

    Console.WriteLine();
    PaintLine($"  ✦ Created {name}/", ConsoleColor.Green);
    Console.WriteLine();
    PaintLine($"      {name}/", ConsoleColor.White);
    PaintLine($"      ├── {name}.csproj", ConsoleColor.Gray);
    PaintLine("      ├── Program.cs", ConsoleColor.Gray);
    PaintLine("      ├── Pages/", ConsoleColor.Gray);
    PaintLine($"      │   └── {pageName}.cs", ConsoleColor.Gray);
    PaintLine("      ├── Components/", ConsoleColor.Gray);
    PaintLine("      └── ViewModels/", ConsoleColor.Gray);
    Console.WriteLine();
    PaintLine("  Next steps:", ConsoleColor.Cyan);
    PaintLine($"      cd {name}", ConsoleColor.White);
    PaintLine("      mochi run", ConsoleColor.White);
    PaintLine("      mochi dev                # hot reload", ConsoleColor.White);
    Console.WriteLine();
}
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

string ComponentTemplate(string name) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class {{name}} : Component
    {
        public override Widget Build() =>
            Column(
                Text("{{name}}"));
    }
    """;

string PageTemplate(string name) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class {{name}} : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty
                    .FillMaxSize()
                    .Padding(24),
                Text("{{name}}", 28));
    }
    """;

string ViewModelTemplate(string name) => $$"""
    using Mochi.UI.MVVM;

    public partial class {{name}} : ViewModel
    {
        [ObservableProperty]
        private string _title = "";
    }
    """;

string BootstrapTemplate(string projectName, string pageName) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Hosting.Avalonia;

    MochiApplication.Create()
        .UseTheme(ThemeData.Dark)
        .UseWindow(options => options.Title = "{{projectName}}")
        .Run<{{pageName}}>();
    """;

string AppPageTemplate() => """
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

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

string CounterPageTemplate() => """
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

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

string DashboardPageTemplate() => """
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class DashboardPage : Component
    {
        public override Widget Build() =>
            Scaffold(
                topBar: AppBar("Dashboard"),
                body: Column(
                    Modifier.Empty.Padding(24),
                    Text("Welcome!", 28),
                    Card(
                        Text("Getting started", 18),
                        Divider(),
                        Text("Edit Pages/DashboardPage.cs to build your app.", 14))),
                bottomBar: AdaptiveNavigation(
                    0,
                    700,
                    null,
                    "Home",
                    "Settings"));
    }
    """;

return await rootCommand.Parse(args).InvokeAsync();
