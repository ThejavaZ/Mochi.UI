using System.CommandLine;
using System.Diagnostics;
using Mochi.CLI;

var rootCommand = new RootCommand("Mochi CLI - Cross-platform declarative UI framework for .NET");

// ── mochi version ──────────────────────────────────────────────
var versionCommand = new Command("version", "Show Mochi version");
versionCommand.SetAction(_ =>
{
    PrintLogo(CliVersion());
    PaintLine($"  Mochi CLI v{CliVersion()}", ConsoleColor.White);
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

    var dotnetAvailable = RunCommand("dotnet", "--version", out var dotnetOutput);
    checks.Add(("dotnet CLI", dotnetAvailable,
        dotnetAvailable ? dotnetOutput.Trim() : "not found"));

    // Environment.Version is the CLI's runtime — the SDK version comes
    // from `dotnet --version` captured above.
    var sdkVersion = dotnetAvailable ? dotnetOutput.Trim() : "";
    var sdkOk = dotnetAvailable &&
                int.TryParse(sdkVersion.Split('.')[0], out var sdkMajor) &&
                sdkMajor >= 10;
    checks.Add((".NET SDK", sdkOk, dotnetAvailable ? sdkVersion : "not found"));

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
    "--template", ["-t"])
{
    Description = "Template: counter, landing, login, dashboard, minimal"
};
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
        Console.WriteLine("    Save a file    Rebuild + hot reload");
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
    var lastBuildErrors = 0;
    var seenBuildErrors = new HashSet<string>();

    // stdout and stderr callbacks run on threadpool threads — serialize
    // console output so lines and counters never interleave.
    var consoleLock = new object();

    void WriteLine(string text, ConsoleColor color)
    {
        lock (consoleLock)
        {
            var elapsed = (DateTime.Now - startTime).TotalSeconds;
            Console.ForegroundColor = color;
            Console.WriteLine($"  [{elapsed:F1}s] {text}");
            Console.ResetColor();
        }
    }

    process.OutputDataReceived += (_, e) =>
    {
        if (e.Data is null) return;
        var line = e.Data.Trim();

        if (string.IsNullOrWhiteSpace(line)) return;

        if (line.Contains("error CS") || line.Contains("error NU") || line.Contains("error MSB"))
        {
            // MSBuild repeats every error in its final recap — print each once per build
            if (!seenBuildErrors.Add(line)) return;

            errorCount++;
            lastBuildErrors++;
            WriteLine($"✗ {line}", ConsoleColor.Red);
        }
        else if (line.Contains("Build succeeded") || line.Contains("Compilación correcta"))
        {
            buildCount++;
            lastBuildErrors = 0;
            seenBuildErrors.Clear();
            WriteLine($"Build #{buildCount} ✓ — save a file to rebuild", ConsoleColor.Green);
        }
        else if (line.Contains("Build started") || line.Contains("Compilación iniciada"))
        {
            lastBuildErrors = 0;
            seenBuildErrors.Clear();
            WriteLine($"Build #{buildCount + 1}...", ConsoleColor.DarkGray);
        }
        else if (line.Contains("Build FAILED") || line.Contains("Build failed") ||
                 line.Contains("Compilación error") || line.Contains("Compilación incorrecta") ||
                 line.Contains("ERROR al compilar"))
        {
            WriteLine(
                lastBuildErrors > 0
                    ? $"Build failed — {lastBuildErrors} error(s). Fix them and save again."
                    : "Build failed.",
                ConsoleColor.Red);
            lastBuildErrors = 0;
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
        else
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

    // Start async output reading — without these, no events ever fire
    // and the user sees nothing after the banner.
    process.BeginOutputReadLine();
    process.BeginErrorReadLine();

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
var newTemplateOption = new Option<string>("--template", ["-t"])
{
    Description = "Template: counter, landing, login, dashboard, minimal"
};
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
    // Scope the cleanup to the solution (or current) directory so we never
    // delete bin/obj of unrelated projects further down the tree.
    var solution = FindSolution();
    var dir = solution is not null
        ? Path.GetDirectoryName(solution)!
        : Directory.GetCurrentDirectory();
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
    if (!TryValidateName(name)) return;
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
    if (!TryValidateName(name)) return;
    if (!TryGetProjectDir(out var baseDir)) return;

    var dir = Path.Combine(baseDir, "Pages");
    Directory.CreateDirectory(dir);

    var filePath = Path.Combine(dir, $"{name}.cs");
    File.WriteAllText(filePath, PageTemplate(name));

    PaintLine($"  ✦ Created Pages/{name}.cs", ConsoleColor.Green);
    PaintLine($"    Tip: host it in MainWindow → body: new ComponentView(new {name}())", ConsoleColor.Gray);
});
rootCommand.Subcommands.Add(makePageCommand);

// ── mochi make:viewmodel ──────────────────────────────────────
var makeVmCommand = new Command("make:viewmodel", "Generate a new ViewModel");
var vmArg = new Argument<string>("name");
makeVmCommand.Arguments.Add(vmArg);

makeVmCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(vmArg)!;
    if (!TryValidateName(name)) return;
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
    RunCommand("dotnet", $"build \"{project}\" --verbosity normal", out var output);

    var warnings = output
        .Split('\n')
        .Select(line => line.TrimEnd('\r'))
        .Where(line => line.Contains(" warning ") || line.StartsWith("warning "))
        .Distinct()
        .ToArray();

    if (warnings.Length == 0)
    {
        PaintLine("  ✓ No warnings found.", ConsoleColor.Green);
        return;
    }

    foreach (var warning in warnings)
    {
        PaintLine($"  ⚠ {warning}", ConsoleColor.Yellow);
    }

    PaintLine($"  {warnings.Length} warning(s).", ConsoleColor.Yellow);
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
        Console.WriteLine($"  dotnet nuget push \"{outputDir}/*.nupkg\" --source https://api.nuget.org/v3/index.json --skip-duplicate");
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
    var lines = new List<string>();

    using (var stream = typeof(Program).Assembly.GetManifestResourceStream("logo.ansi"))
    {
        if (stream is not null)
        {
            using var reader = new StreamReader(stream);
            var art = reader.ReadToEnd().Split('\n');
            lines.AddRange(art);
        }
    }

    var info = new[]
    {
        "",
        $"  Mochi.UI v{version} · Declarative UI for .NET",
        "  Pure C# · No XAML",
        "",
    };

    Console.WriteLine();

    // The art already carries ANSI colors, so print it as-is
    foreach (var line in lines)
    {
        Console.WriteLine(line);
    }

    // Type the info text out character by character
    foreach (var line in info)
    {
        TypeLine(line, ConsoleColor.Gray, delayMs: 12);
    }
}

void TypeLine(string text, ConsoleColor color, int delayMs)
{
    Console.ForegroundColor = color;

    // Skip the typewriter effect when output is redirected (logs, pipes)
    if (Console.IsOutputRedirected || delayMs <= 0)
    {
        Console.Write(text);
    }
    else
    {
        foreach (var ch in text)
        {
            Console.Write(ch);
            Thread.Sleep(delayMs);
        }
    }

    Console.ResetColor();
    Console.WriteLine();
}

string CliVersion() => VersionResolver.Current;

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
    var validTemplates = new[] { "counter", "landing", "login", "dashboard", "minimal" };
    if (!validTemplates.Contains(template))
    {
        PaintLine($"  ✗ Unknown template '{template}'.", ConsoleColor.Red);
        PaintLine($"    Valid templates: {string.Join(", ", validTemplates)}", ConsoleColor.Gray);
        Console.WriteLine();
        return;
    }

    PrintLogo(CliVersion());
    PaintLine($"  Creating {name} from template '{template}'...", ConsoleColor.Gray);

    var dir = Path.Combine(Directory.GetCurrentDirectory(), name);
    if (Directory.Exists(dir))
    {
        PaintLine($"  ✗ Directory '{name}' already exists.", ConsoleColor.Red);
        Console.WriteLine();
        return;
    }

    Directory.CreateDirectory(dir);

    var csproj = $$"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
            <ImplicitUsings>enable</ImplicitUsings>
            <Nullable>enable</Nullable>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="Mochi.UI.Core" Version="{{CliVersion()}}" />
            <PackageReference Include="Mochi.UI.Runtime" Version="{{CliVersion()}}" />
            <PackageReference Include="Mochi.UI.Controls" Version="{{CliVersion()}}" />
            <PackageReference Include="Mochi.UI.Layout" Version="{{CliVersion()}}" />
            <PackageReference Include="Mochi.UI.Navigation" Version="{{CliVersion()}}" />
            <PackageReference Include="Mochi.UI.MVVM" Version="{{CliVersion()}}" />
            <PackageReference Include="Mochi.UI.Hosting.Avalonia" Version="{{CliVersion()}}" />
            <PackageReference Include="Avalonia.Desktop" Version="12.2.1" />
          </ItemGroup>
        </Project>
        """;
    File.WriteAllText(Path.Combine(dir, $"{name}.csproj"), csproj);

    // Flutter-like architecture: Program (bootstrap) → MainWindow (Scaffold
    // shell) → Pages (Components hosted via ComponentView)
    var (pageName, pageContent, width, height, tabLabel) = template switch
    {
        "counter" => ("CounterPage", CounterPageTemplate(), 480, 680, "Counter"),
        "landing" => ("LandingPage", LandingPageTemplate(), 1024, 760, ""),
        "login" => ("LoginPage", LoginPageTemplate(), 480, 640, ""),
        "dashboard" => ("DashboardPage", DashboardPageTemplate(), 1024, 720, "Dashboard"),
        _ => ("AppPage", AppPageTemplate(), 800, 600, "")
    };

    var withNavigation = tabLabel.Length > 0;
    var topBarTitle = template == "login" ? "Sign in" : name;

    File.WriteAllText(Path.Combine(dir, "Program.cs"), BootstrapTemplate(name, width, height));
    File.WriteAllText(
        Path.Combine(dir, "MainWindow.cs"),
        MainWindowTemplate(name, topBarTitle, pageName, tabLabel, withNavigation));

    Directory.CreateDirectory(Path.Combine(dir, "Pages"));
    File.WriteAllText(Path.Combine(dir, "Pages", $"{pageName}.cs"), pageContent);
    if (withNavigation)
    {
        File.WriteAllText(
            Path.Combine(dir, "Pages", "SettingsPage.cs"),
            SettingsPageTemplate());
    }

    Directory.CreateDirectory(Path.Combine(dir, "Components"));
    Directory.CreateDirectory(Path.Combine(dir, "ViewModels"));

    File.WriteAllText(
        Path.Combine(dir, "README.md"),
        ReadmeTemplate(name, pageName));

    Console.WriteLine();
    PaintLine($"  ✦ Created {name}/", ConsoleColor.Green);
    Console.WriteLine();
    PaintLine($"      {name}/", ConsoleColor.White);
    PaintLine($"      ├── {name}.csproj", ConsoleColor.Gray);
    PaintLine("      ├── README.md               # project guide", ConsoleColor.Gray);
    PaintLine("      ├── Program.cs              # bootstrap", ConsoleColor.Gray);
    PaintLine("      ├── MainWindow.cs           # Scaffold shell", ConsoleColor.Gray);
    PaintLine("      ├── Pages/", ConsoleColor.Gray);
    if (withNavigation)
    {
        PaintLine($"      │   ├── {pageName}.cs", ConsoleColor.Gray);
        PaintLine("      │   └── SettingsPage.cs", ConsoleColor.Gray);
    }
    else
    {
        PaintLine($"      │   └── {pageName}.cs", ConsoleColor.Gray);
    }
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
        var projects = Directory.GetFiles(dir, "*.csproj");
        if (projects.Length > 1)
        {
            PaintLine(
                $"  ⚠ Multiple .csproj in {dir} — using {Path.GetFileName(projects[0])}.",
                ConsoleColor.Yellow);
        }

        if (projects.Length > 0) return projects[0];
        dir = Path.GetDirectoryName(dir);
    }
    return null;
}

bool TryValidateName(string name)
{
    var valid = ProjectNameValidator.IsValidCSharpIdentifier(name);

    if (valid)
    {
        return true;
    }

    Console.Error.WriteLine($"  ✗ '{name}' is not a valid C# identifier.");
    Console.Error.WriteLine("    Use letters, digits and underscores (not starting with a digit).");
    return false;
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

        // Read both streams concurrently — reading only stdout first can
        // deadlock when stderr fills its buffer.
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        output = stdout.Result + stderr.Result;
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

string BootstrapTemplate(string projectName, int width, int height) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Hosting.Avalonia;

    MochiApplication.Create()
        .UseTheme(ThemeData.Light)
        .UseWindow(options =>
        {
            options.Title = "{{projectName}}";
            options.Width = {{width}};
            options.Height = {{height}};
        })
        .Run<MainWindow>();
    """;

string MainWindowTemplate(
    string projectName,
    string title,
    string pageName,
    string tab1,
    bool withNavigation)
{
    var camel = char.ToLowerInvariant(pageName[0]) + pageName.Substring(1);

    return withNavigation
        ? $$"""
            using Mochi.UI.Controls;
            using Mochi.UI.Core;
            using Mochi.UI.Runtime;
            using static Mochi.UI.Controls.Widgets;

            /// <summary>
            /// Application shell — like Flutter's MaterialApp or WPF's MainWindow.
            /// Owns the chrome (app bar, navigation) and hosts pages.
            /// </summary>
            public sealed class MainWindow : Component
            {
                // Pages are held in fields so they keep their state across rebuilds
                private readonly {{pageName}} _{{camel}} = new();
                private readonly SettingsPage _settingsPage = new();

                public override Widget Build()
                {
                    var tab = UseState(0);

                    return Scaffold(
                        topBar: AppBar("{{title}}").WithCenterTitle(),
                        body: tab.Value == 0
                            ? new ComponentView(_{{camel}})
                            : new ComponentView(_settingsPage),
                        bottomBar: NavigationBar(
                            tab.Value,
                            value => tab.Value = value,
                            "{{tab1}}", "Settings"));
                }
            }
            """
        : $$"""
            using Mochi.UI.Controls;
            using Mochi.UI.Core;
            using Mochi.UI.Runtime;
            using static Mochi.UI.Controls.Widgets;

            /// <summary>
            /// Application shell — like Flutter's MaterialApp or WPF's MainWindow.
            /// Owns the chrome (app bar) and hosts the main page.
            /// </summary>
            public sealed class MainWindow : Component
            {
                // Pages are held in fields so they keep their state across rebuilds
                private readonly {{pageName}} _{{camel}} = new();

                public override Widget Build() =>
                    Scaffold(
                        topBar: AppBar("{{title}}").WithCenterTitle(),
                        body: new ComponentView(_{{camel}}));
            }
            """;
}

string SettingsPageTemplate() => """
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class SettingsPage : Component
    {
        public override Widget Build()
        {
            var darkMode = UseState(false);
            var notifications = UseState(true);

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Text("Settings", 28).WithWeight(FontWeight.Bold),
                Spacer(16),
                Card(
                    Column(
                        Modifier.Empty.Padding(16),
                        Row(
                            Text("Dark mode", 16),
                            Spacer(16),
                            Switch(darkMode.Value, "", value => darkMode.Value = value)),
                        Spacer(12),
                        Row(
                            Text("Notifications", 16),
                            Spacer(16),
                            Switch(notifications.Value, "",
                                value => notifications.Value = value)))));
        }
    }
    """;

string ReadmeTemplate(string projectName, string pageName) => $$"""
    # {{projectName}}

    A desktop app built with **[Mochi.UI](https://github.com/ThejavaZ/Mochi.UI)** — a
    declarative, reactive UI framework for .NET. Pure C#, no XAML.

    ## Getting started

    ```bash
    mochi run        # run the app
    mochi dev        # run with hot reload (save a file → rebuild)
    mochi build      # build the project
    ```

    ## Project structure

    ```
    {{projectName}}/
    ├── Program.cs            # bootstrap: theme, window, runs MainWindow
    ├── MainWindow.cs         # app shell (Scaffold: app bar, body, navigation)
    ├── Pages/                # pages — each one a Component with its own state
    │   └── {{pageName}}.cs
    ├── Components/           # reusable pieces → mochi make:component <name>
    ├── ViewModels/           # MVVM view models → mochi make:viewmodel <name>
    └── {{projectName}}.csproj
    ```

    ## Core concepts

    ### Component — every screen

    ```csharp
    public sealed class {{pageName}} : Component
    {
        public override Widget Build()
        {
            var count = UseState(0);   // reactive state
            return Column(
                Text($"Count: {count.Value}"),
                Button("Increment", () => count.Value++));
        }
    }
    ```

    Changing a `UseState` value rebuilds the UI automatically.

    ### Scaffold — the shell

    `MainWindow` holds the chrome (app bar, body, navigation) and hosts pages:

    ```csharp
    body: new ComponentView(_{{char.ToLowerInvariant(pageName[0])}}{{pageName.Substring(1)}})
    ```

    `ComponentView` mounts a nested Component, so every page keeps its own
    independent state — just like Flutter's widget composition.

    ## Commands

    | Command | Description |
    |---------|-------------|
    | `mochi dev` | Run with hot reload |
    | `mochi run` | Run once |
    | `mochi make:page <name>` | Add a page in `Pages/` |
    | `mochi make:component <name>` | Add a reusable component |
    | `mochi make:viewmodel <name>` | Add a ViewModel (MVVM) |

    ## Learn more

    - [Getting started](https://github.com/ThejavaZ/Mochi.UI/blob/main/docs/getting-started/quick-start.md)
    - [Architecture](https://github.com/ThejavaZ/Mochi.UI/blob/main/docs/architecture/overview.md)
    - [All docs](https://github.com/ThejavaZ/Mochi.UI/tree/main/docs)
    """;

string AppPageTemplate() => """
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class AppPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Column(
                        Modifier.Empty.Padding(32).Center(),
                        Text("Hello from Mochi!", 24).WithWeight(FontWeight.Bold),
                        Spacer(8),
                        Text("Edit Pages/AppPage.cs to build your app", 14)
                            with { TextColor = ThemeData.Default.MutedText })),
                Spacer(16),
                Button("Click me", () => { }));
    }
    """;

string CounterPageTemplate() => """
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class CounterPage : Component
    {
        public override Widget Build()
        {
            var count = UseState(0);

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Column(
                        Modifier.Empty.Padding(40).Center(),
                        Text("CURRENT COUNT", 13)
                            with { TextColor = ThemeData.Default.MutedText },
                        Spacer(8),
                        Text($"{count.Value}", 64).WithWeight(FontWeight.Bold),
                        Spacer(4),
                        Text("Press Increment to count up", 14)
                            with { TextColor = ThemeData.Default.MutedText })),
                Spacer(20),
                Row(
                    Button("Reset", () => count.Value = 0)
                        .WithVariant(ButtonVariant.Secondary),
                    Spacer(12),
                    Button("Increment", () => count.Value++)));
        }
    }
    """;

string LoginPageTemplate() => """
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class LoginPage : Component
    {
        public override Widget Build()
        {
            var email = UseState("");
            var password = UseState("");

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Modifier.Empty.Width(360),
                    Column(
                        Modifier.Empty.Padding(24),
                        Text("Welcome back", 24).WithWeight(FontWeight.Bold),
                        Spacer(4),
                        Text("Sign in to continue", 14)
                            with { TextColor = ThemeData.Default.MutedText },
                        Spacer(20),
                        TextField(email.Value, "Email address",
                            value => email.Value = value),
                        Spacer(12),
                        PasswordField(password.Value, "Password",
                            value => password.Value = value),
                        Spacer(20),
                        Button("Sign in", () => { }))),
                Spacer(12),
                Text("Don't have an account? Sign up", 14)
                    with { TextColor = ThemeData.Default.MutedText });
        }
    }
    """;

string LandingPageTemplate() => """
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class LandingPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(32).Center(),
                Text("Build beautiful UIs", 40).WithWeight(FontWeight.Bold),
                Spacer(8),
                Text("Declarative · reactive · pure C# — no XAML.", 18)
                    with { TextColor = ThemeData.Default.MutedText },
                Spacer(28),
                Row(
                    Button("Get Started", () => { }),
                    Spacer(12),
                    Button("Documentation", () => { })
                        .WithVariant(ButtonVariant.Secondary)),
                Spacer(36),
                Row(
                    FeatureCard("Declarative",
                        "Describe the UI you want and let Mochi render it."),
                    Spacer(16),
                    FeatureCard("Reactive",
                        "UseState updates your UI automatically."),
                    Spacer(16),
                    FeatureCard("Own layout",
                        "A constraint-based engine, no Avalonia layout.")));

        private static Widget FeatureCard(string title, string description) =>
            Card(
                Modifier.Empty.Width(240),
                Column(
                    Modifier.Empty.Padding(20),
                    Text(title, 18).WithWeight(FontWeight.Bold),
                    Spacer(8),
                    Text(description, 14)
                        with { TextColor = ThemeData.Default.MutedText }));
    }
    """;

string DashboardPageTemplate() => """
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    public sealed class DashboardPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Text("Welcome back!", 28).WithWeight(FontWeight.Bold),
                Spacer(4),
                Text("Here's your overview for today", 14)
                    with { TextColor = ThemeData.Default.MutedText },
                Spacer(20),
                Row(
                    StatCard("Revenue", "$12,450", "+12%"),
                    Spacer(12),
                    StatCard("Users", "1,234", "+5%"),
                    Spacer(12),
                    StatCard("Orders", "567", "-2%")),
                Spacer(16),
                Card(
                    Column(
                        Modifier.Empty.Padding(20),
                        Text("Getting started", 18).WithWeight(FontWeight.Bold),
                        Spacer(8),
                        Divider(),
                        Spacer(8),
                        Text("1. Explore the controls in your terminal", 14),
                        Spacer(6),
                        Text("2. Edit Pages/DashboardPage.cs", 14),
                        Spacer(6),
                        Text("3. Add pages with mochi make:page <name>", 14))),
                Spacer(16),
                Row(
                    Button("Get Started", () => { }),
                    Spacer(12),
                    Button("Read the docs", () => { })
                        .WithVariant(ButtonVariant.Secondary)));
    }
    """;

return await rootCommand.Parse(args).InvokeAsync();
