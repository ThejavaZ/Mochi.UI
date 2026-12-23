using System.CommandLine;
using System.Diagnostics;
using Mochi.CLI;

namespace Mochi.CLI;

/// <summary>Registers all Mochi CLI commands and owns command helpers.</summary>
public static class CliCommands
{
    public static RootCommand Create()
    {
    var rootCommand = new RootCommand("Mochi CLI - Cross-platform declarative UI framework for .NET");

    // ── mochi version ──────────────────────────────────────────────
    var versionCommand = new Command("version", "Show Mochi version");
    versionCommand.SetAction(_ =>
    {
        CliLogo.Print(CliVersion());
        ConsoleRenderer.Line($"  Mochi CLI v{CliVersion()}", ConsoleColor.White);
        ConsoleRenderer.Line($"  .NET {Environment.Version}", ConsoleColor.Gray);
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

        var projectForDoctor = ProjectLocator.FindProject(Directory.GetCurrentDirectory());
        if (projectForDoctor is not null)
        {
            var mixed = ExtraCommands.FindMixedPackageVersions(projectForDoctor);
            checks.Add((
                "Package versions",
                mixed.Length == 0,
                mixed.Length == 0 ? "consistent" : string.Join("; ", mixed)));
        }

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
    AddProjectOptions(createCommand, out var createTheme, out var createNamespace, out var createNoReadme);

    createCommand.SetAction(parseResult =>
    {
        var name = parseResult.GetValue(createNameArg)!;
        var template = parseResult.GetValue(createTemplateOption) ?? "counter";
        CreateProject(
            name,
            template,
            parseResult.GetValue(createTheme) ?? "system",
            parseResult.GetValue(createNamespace),
            parseResult.GetValue(createNoReadme));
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
    AddProjectOptions(newCommand, out var newTheme, out var newNamespace, out var newNoReadme);

    newCommand.SetAction(parseResult =>
    {
        var name = parseResult.GetValue(newNameArg)!;
        var template = parseResult.GetValue(newTemplateOption) ?? "counter";
        CreateProject(
            name,
            template,
            parseResult.GetValue(newTheme) ?? "system",
            parseResult.GetValue(newNamespace),
            parseResult.GetValue(newNoReadme));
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


    AddGenerator(rootCommand, "make:component", "Generate a new component", ["mco"], GeneratorKind.Component);
    AddGenerator(rootCommand, "make:page", "Generate a new page", ["mp"], GeneratorKind.Page);
    AddGenerator(
        rootCommand,
        "make:viewmodel", "Generate a new ViewModel", ["make:vm", "mvm"],
        GeneratorKind.ViewModel);
    AddGenerator(rootCommand, "make:model", "Generate a new model", ["mm"], GeneratorKind.Model);

    // ── mochi analyze ──────────────────────────────────────────────
    var analyzeCommand = new Command("analyze", "Run code analysis on the project");
    var analyzeLayoutOption = new Option<bool>("--layout")
    {
        Description = "Also check layout hazards (mixed versions, text truncation)"
    };
    analyzeCommand.Options.Add(analyzeLayoutOption);

    analyzeCommand.SetAction(parseResult =>
    {
        var project = FindProject();
        if (project is null)
        {
            Console.Error.WriteLine("  No .csproj found.");
            return;
        }

        if (parseResult.GetValue(analyzeLayoutOption))
        {
            var projectDir = Path.GetDirectoryName(project)!;
            var mixed = ExtraCommands.FindMixedPackageVersions(project);
            foreach (var issue in mixed)
            {
                ConsoleRenderer.Error(issue);
            }

            var clips = Directory.GetFiles(projectDir, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") &&
                            !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
                .SelectMany(f => File.ReadAllText(f).Split('\n')
                    .Select((line, i) => (File: Path.GetRelativePath(projectDir, f), Line: i + 1, Text: line)))
                .Where(x => x.Text.Contains("TextOverflow.Clip"))
                .ToArray();

            foreach (var clip in clips)
            {
                ConsoleRenderer.Line(
                    $"  ⚠ {clip.File}:{clip.Line} uses TextOverflow.Clip — text can be silently truncated.",
                    ConsoleColor.Yellow);
            }

            if (mixed.Length == 0 && clips.Length == 0)
            {
                ConsoleRenderer.Line("  ✓ No layout hazards found.", ConsoleColor.Green);
            }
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
            ConsoleRenderer.Line("  ✓ No warnings found.", ConsoleColor.Green);
            return;
        }

        foreach (var warning in warnings)
        {
            ConsoleRenderer.Line($"  ⚠ {warning}", ConsoleColor.Yellow);
        }

        ConsoleRenderer.Line($"  {warnings.Length} warning(s).", ConsoleColor.Yellow);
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
        rootCommand.AddExtraCommands();
        return rootCommand;
    }

    private static void AddProjectOptions(
        Command command,
        out Option<string> theme,
        out Option<string> customNamespace,
        out Option<bool> noReadme)
    {
        theme = new Option<string>("--theme")
        {
            Description = "Initial theme: light, dark or system"
        };
        customNamespace = new Option<string>("--namespace", ["-n"])
        {
            Description = "Root namespace for generated files"
        };
        noReadme = new Option<bool>("--no-readme")
        {
            Description = "Do not generate README.md"
        };
        command.Options.Add(theme);
        command.Options.Add(customNamespace);
        command.Options.Add(noReadme);
    }

    private static string CliVersion() => VersionResolver.Current;

    private static void CreateProject(
        string name,
        string template,
        string theme,
        string? customNamespace,
        bool noReadme)
    {
        var themes = new[] { "light", "dark", "system" };
        if (!themes.Contains(theme, StringComparer.OrdinalIgnoreCase))
        {
            ConsoleRenderer.Error($"Unknown theme '{theme}'.");
            ConsoleRenderer.Hint($"Valid themes: {string.Join(", ", themes)}");
            return;
        }
        var validTemplates = new[] { "counter", "landing", "login", "dashboard", "minimal" };
        if (!validTemplates.Contains(template))
        {
            ConsoleRenderer.Line($"  ✗ Unknown template '{template}'.", ConsoleColor.Red);
            ConsoleRenderer.Line($"    Valid templates: {string.Join(", ", validTemplates)}", ConsoleColor.Gray);
            Console.WriteLine();
            return;
        }

        CliLogo.Print(CliVersion());
        ConsoleRenderer.Line($"  Creating {name} from template '{template}'...", ConsoleColor.Gray);

        var dir = Path.Combine(Directory.GetCurrentDirectory(), name);
        if (Directory.Exists(dir))
        {
            ConsoleRenderer.Line($"  ✗ Directory '{name}' already exists.", ConsoleColor.Red);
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
        var ns = customNamespace is not null
            ? GeneratorService.BuildNamespace(customNamespace, "")
            : GeneratorService.BuildNamespace(name, "");
        var (pageName, pageContent, width, height, tabLabel) = template switch
        {
            "counter" => ("CounterPage", ProjectTemplates.CounterPageTemplate(ns), 480, 680, "Counter"),
            "landing" => ("LandingPage", ProjectTemplates.LandingPageTemplate(ns), 1024, 760, ""),
            "login" => ("LoginPage", ProjectTemplates.LoginPageTemplate(ns), 480, 640, ""),
            "dashboard" => ("DashboardPage", ProjectTemplates.DashboardPageTemplate(ns), 1024, 720, "Dashboard"),
            _ => ("AppPage", ProjectTemplates.AppPageTemplate(ns), 800, 600, "")
        };

        var withNavigation = tabLabel.Length > 0;
        var topBarTitle = template == "login" ? "Sign in" : name;

        File.WriteAllText(
            Path.Combine(dir, "Program.cs"),
            ProjectTemplates.BootstrapTemplate(name, ns, theme.ToLowerInvariant(), width, height));
        File.WriteAllText(
            Path.Combine(dir, "MainWindow.cs"),
            ProjectTemplates.MainWindowTemplate(name, ns, topBarTitle, pageName, tabLabel, withNavigation));

        Directory.CreateDirectory(Path.Combine(dir, "Pages"));
        File.WriteAllText(Path.Combine(dir, "Pages", $"{pageName}.cs"), pageContent);
        if (withNavigation)
        {
            File.WriteAllText(
                Path.Combine(dir, "Pages", "SettingsPage.cs"),
                ProjectTemplates.SettingsPageTemplate(ns));
        }

        Directory.CreateDirectory(Path.Combine(dir, "Components"));
        Directory.CreateDirectory(Path.Combine(dir, "ViewModels"));
        Directory.CreateDirectory(Path.Combine(dir, "Models"));

        if (!noReadme)
        {
            File.WriteAllText(
                Path.Combine(dir, "README.md"),
                ProjectTemplates.ReadmeTemplate(name, pageName));
        }

        Console.WriteLine();
        ConsoleRenderer.Line($"  ✦ Created {name}/", ConsoleColor.Green);
        Console.WriteLine();
        ConsoleRenderer.Line($"      {name}/", ConsoleColor.White);
        ConsoleRenderer.Line($"      ├── {name}.csproj", ConsoleColor.Gray);
        if (!noReadme)
        {
            ConsoleRenderer.Line("      ├── README.md               # project guide", ConsoleColor.Gray);
        }
        ConsoleRenderer.Line("      ├── Program.cs              # bootstrap", ConsoleColor.Gray);
        ConsoleRenderer.Line("      ├── MainWindow.cs           # Scaffold shell", ConsoleColor.Gray);
        ConsoleRenderer.Line("      ├── Pages/", ConsoleColor.Gray);
        if (withNavigation)
        {
            ConsoleRenderer.Line($"      │   ├── {pageName}.cs", ConsoleColor.Gray);
            ConsoleRenderer.Line("      │   └── SettingsPage.cs", ConsoleColor.Gray);
        }
        else
        {
            ConsoleRenderer.Line($"      │   └── {pageName}.cs", ConsoleColor.Gray);
        }
        ConsoleRenderer.Line("      ├── Components/", ConsoleColor.Gray);
        ConsoleRenderer.Line("      ├── ViewModels/", ConsoleColor.Gray);
        ConsoleRenderer.Line("      └── Models/", ConsoleColor.Gray);
        Console.WriteLine();
        ConsoleRenderer.Line("  Next steps:", ConsoleColor.Cyan);
        ConsoleRenderer.Line($"      cd {name}", ConsoleColor.White);
        ConsoleRenderer.Line("      mochi run", ConsoleColor.White);
        ConsoleRenderer.Line("      mochi dev                # hot reload", ConsoleColor.White);
        Console.WriteLine();
    }
    private static string? FindProject()
    {
        var project = ProjectLocator.FindProject(Directory.GetCurrentDirectory());
        if (project is null)
        {
            return null;
        }

        var directory = Path.GetDirectoryName(project)!;
        var siblings = Directory.GetFiles(directory, "*.csproj");
        if (siblings.Length > 1)
        {
            ConsoleRenderer.Line(
                $"  ⚠ Multiple .csproj in {directory} — using {Path.GetFileName(project)}.",
                ConsoleColor.Yellow);
        }

        return project;
    }

    private static string? FindSolution()
    {
        return ProjectLocator.FindSolution(Directory.GetCurrentDirectory());
    }

    private static bool RunCommand(string command, string args, out string output)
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

    private static void RunProcess(string command, string args)
    {
        var psi = new ProcessStartInfo(command, args)
        {
            UseShellExecute = false
        };
        using var process = Process.Start(psi);
        process?.WaitForExit();
    }


    // ── generators ─────────────────────────────────────────────────
        private static void AddGenerator(
        RootCommand root,
        string name,
        string description,
        string[] aliases,
        GeneratorKind kind)
    {
        var command = new Command(name, description);
        foreach (var alias in aliases)
        {
            command.Aliases.Add(alias);
        }

        var nameArg = new Argument<string>("name");
        command.Arguments.Add(nameArg);

        var outputOption = new Option<string>("--output", ["-o"])
        {
            Description = "Destination folder relative to the project root"
        };
        command.Options.Add(outputOption);

        command.SetAction(parseResult =>
        {
            Environment.ExitCode = GeneratorService.Generate(
                kind,
                parseResult.GetValue(nameArg)!,
                parseResult.GetValue(outputOption),
                Directory.GetCurrentDirectory());
        });

        root.Subcommands.Add(command);
    }
}
