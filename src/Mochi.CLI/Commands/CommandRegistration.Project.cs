using System.CommandLine;
using System.Diagnostics;
using Mochi.CLI;

namespace Mochi.CLI;

public static partial class CliCommands
{
    private static void RegisterProjectCommands(RootCommand rootCommand)
    {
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

            if (ArchitectureInfo.Read(projectForDoctor) == MochiArchitecture.Clean)
            {
                var projectDir = Path.GetDirectoryName(projectForDoctor)!;
                var violations = Directory.GetFiles(projectDir, "*.cs", SearchOption.AllDirectories)
                    .Where(path =>
                    {
                        var rel = Path.GetRelativePath(projectDir, path).Replace('\\', '/');
                        return (rel.Contains("/Pages/") || rel.StartsWith("Components/")) &&
                               File.ReadAllText(path).Contains(".Infrastructure", StringComparison.Ordinal);
                    })
                    .Select(path => Path.GetRelativePath(projectDir, path).Replace('\\', '/'))
                    .ToArray();
                checks.Add((
                    "Architecture",
                    violations.Length == 0,
                    violations.Length == 0
                        ? "clean boundaries"
                        : $"Presentation references Infrastructure: {string.Join("; ", violations)}"));
            }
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
    AddOutputOption(createCommand, out var createOutput);
    AddArchitectureOptions(createCommand, out var createArch, out var createWith, out var createDryRun);

    createCommand.SetAction(parseResult =>
    {
        var name = parseResult.GetValue(createNameArg)!;
        var template = parseResult.GetValue(createTemplateOption) ?? "counter";
        return CreateProject(
            name,
            template,
            parseResult.GetValue(createTheme) ?? "system",
            parseResult.GetValue(createNamespace),
            parseResult.GetValue(createNoReadme),
            createSolution: false,
            solutionPath: null,
            output: parseResult.GetValue(createOutput),
            architecture: parseResult.GetValue(createArch) ?? "simple",
            with: parseResult.GetValue(createWith),
            dryRun: parseResult.GetValue(createDryRun));
    });
    rootCommand.Subcommands.Add(createCommand);

    // ── mochi run ──────────────────────────────────────────────────
    var runCommand = new Command("run", "Run the current Mochi project");
    var runProjectOption = AddProjectOption(runCommand);
    runCommand.SetAction(parseResult =>
    {
        var project = ResolveProject(parseResult.GetValue(runProjectOption));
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
    var buildProjectOption = AddProjectOption(buildCommand);
    buildCommand.Options.Add(buildConfigOption);

    buildCommand.SetAction(parseResult =>
    {
        var config = parseResult.GetValue(buildConfigOption) ?? "Debug";
        var project = ResolveProject(parseResult.GetValue(buildProjectOption));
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
    var testProjectOption = AddProjectOption(testCommand);
    testCommand.SetAction(parseResult =>
    {
        var explicitProject = parseResult.GetValue(testProjectOption);
        var solution = explicitProject is null
            ? FindSolution()
            : ProjectLocator.FindSolution(Path.GetDirectoryName(Path.GetFullPath(explicitProject))!);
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
    AddOutputOption(newCommand, out var newOutput);
    AddArchitectureOptions(newCommand, out var newArch, out var newWith, out var newDryRun);
    var newSlnOption = new Option<bool>("--sln")
    {
        Description = "Create a solution beside the project and add the project"
    };
    var newSolutionOption = new Option<string>("--solution")
    {
        Description = "Add the project to an existing .slnx or .sln"
    };
    newCommand.Options.Add(newSlnOption);
    newCommand.Options.Add(newSolutionOption);

    newCommand.SetAction(async parseResult =>
    {
        var name = parseResult.GetValue(newNameArg)!;
        var template = parseResult.GetValue(newTemplateOption) ?? "counter";
        var createSolution = parseResult.GetValue(newSlnOption);
        var solution = parseResult.GetValue(newSolutionOption);
        if (createSolution && solution is not null)
        {
            ConsoleRenderer.Error("--sln and --solution cannot be used together.");
            ConsoleRenderer.Hint("Use --sln for a new solution or --solution <path> for an existing one.");
            return 1;
        }

        return CreateProject(
            name,
            template,
            parseResult.GetValue(newTheme) ?? "system",
            parseResult.GetValue(newNamespace),
            parseResult.GetValue(newNoReadme),
            createSolution,
            solution,
            parseResult.GetValue(newOutput),
            parseResult.GetValue(newArch) ?? "simple",
            parseResult.GetValue(newWith),
            parseResult.GetValue(newDryRun));
    });
    rootCommand.Subcommands.Add(newCommand);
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

    private static void AddOutputOption(Command command, out Option<string> output)
    {
        output = new Option<string>("--output", ["-o"])
        {
            Description = "Parent directory for the generated project"
        };
        command.Options.Add(output);
    }

    private static void AddArchitectureOptions(
        Command command,
        out Option<string> architecture,
        out Option<string> with,
        out Option<bool> dryRun)
    {
        architecture = new Option<string>("--architecture", ["-a"])
        {
            Description = "Project layout: simple, feature-based or clean"
        };
        architecture.DefaultValueFactory = _ => "simple";
        with = new Option<string>("--with")
        {
            Description = "Capabilities: mvvm, navigation, animation, forms, hotreload, themes, localization"
        };
        dryRun = new Option<bool>("--dry-run")
        {
            Description = "Show the files that would be generated without writing"
        };
        command.Options.Add(architecture);
        command.Options.Add(with);
        command.Options.Add(dryRun);
    }

    private static int CreateProject(
        string name,
        string template,
        string theme,
        string? customNamespace,
        bool noReadme,
        bool createSolution = false,
        string? solutionPath = null,
        string? output = null,
        string architecture = "simple",
        string? with = null,
        bool dryRun = false)
    {
        if (!ArchitectureInfo.TryParse(architecture, out var arch))
        {
            ConsoleRenderer.Error($"Unknown architecture '{architecture}'.");
            ConsoleRenderer.Hint("Valid architectures: simple, feature-based, clean.");
            return 1;
        }

        var validCapabilities = new[] { "mvvm", "navigation", "animation", "forms", "hotreload", "themes", "localization" };
        var capabilities = string.IsNullOrWhiteSpace(with)
            ? []
            : with.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        foreach (var capability in capabilities)
        {
            if (!validCapabilities.Contains(capability, StringComparer.OrdinalIgnoreCase))
            {
                ConsoleRenderer.Error($"Unknown capability '{capability}'.");
                ConsoleRenderer.Hint($"Valid capabilities: {string.Join(", ", validCapabilities)}");
                return 1;
            }
        }

        var themes = new[] { "light", "dark", "system" };
        if (!themes.Contains(theme, StringComparer.OrdinalIgnoreCase))
        {
            ConsoleRenderer.Error($"Unknown theme '{theme}'.");
            ConsoleRenderer.Hint($"Valid themes: {string.Join(", ", themes)}");
            return 1;
        }
        var validTemplates = new[] { "counter", "landing", "login", "dashboard", "minimal" };
        if (!validTemplates.Contains(template))
        {
            ConsoleRenderer.Line($"  ✗ Unknown template '{template}'.", ConsoleColor.Red);
            ConsoleRenderer.Line($"    Valid templates: {string.Join(", ", validTemplates)}", ConsoleColor.Gray);
            Console.WriteLine();
            return 1;
        }

        CliLogo.Print(CliVersion());
        ConsoleRenderer.Line($"  Creating {name} from template '{template}'...", ConsoleColor.Gray);

        var parent = string.IsNullOrWhiteSpace(output)
            ? Directory.GetCurrentDirectory()
            : Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), output));
        Directory.CreateDirectory(parent);
        var dir = Path.Combine(parent, name);
        if (Directory.Exists(dir))
        {
            ConsoleRenderer.Line($"  ✗ Directory '{name}' already exists.", ConsoleColor.Red);
            Console.WriteLine();
            return 1;
        }
        if (dryRun)
        {
            ConsoleRenderer.Line(
                $"  Would create {name}/ ({ArchitectureInfo.Token(arch)} architecture, template '{template}')",
                ConsoleColor.Cyan);
            if (createSolution)
            {
                ConsoleRenderer.Line($"  Would create {name}.slnx", ConsoleColor.Cyan);
            }

            return 0;
        }

        Directory.CreateDirectory(dir);

        var architectureToken = ArchitectureInfo.Token(arch);
        var capabilitiesToken = string.Join(",", capabilities.Select(c => c.ToLowerInvariant()));
        var csproj = $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <MochiArchitecture>{{architectureToken}}</MochiArchitecture>
                <MochiFeatures>{{capabilitiesToken}}</MochiFeatures>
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
              <ItemGroup>
                <Content Include="Assets\**\*" CopyToOutputDirectory="PreserveNewest" />
              </ItemGroup>
            </Project>
            """;
        File.WriteAllText(Path.Combine(dir, $"{name}.csproj"), csproj);

        var ns = customNamespace is not null
            ? GeneratorService.BuildNamespace(customNamespace, "")
            : GeneratorService.BuildNamespace(name, "");
        var isFeatureBased = arch != MochiArchitecture.Simple;
        var starterPage = template switch
        {
            "counter" => "CounterPage",
            "landing" => "LandingPage",
            "login" => "LoginPage",
            "dashboard" => "DashboardPage",
            _ => "AppPage"
        };
        var pageFeature = ArchitectureInfo.DeriveFeature(starterPage);
        var pageRootNs = isFeatureBased ? $"{ns}.Features.{pageFeature}" : ns;
        var settingsRootNs = isFeatureBased ? $"{ns}.Features.Settings" : ns;
        var pageFolder = isFeatureBased ? $"Features/{pageFeature}/Pages" : "Pages";
        var settingsFolder = isFeatureBased ? "Features/Settings/Pages" : "Pages";
        var (_, width, height, tabLabel) = template switch
        {
            "counter" => ("", 480, 680, "Counter"),
            "landing" => ("", 1024, 760, ""),
            "login" => ("", 480, 640, ""),
            "dashboard" => ("", 1024, 720, "Dashboard"),
            _ => ("", 800, 600, "")
        };
        var pageContent = template switch
        {
            "counter" => ProjectTemplates.CounterPageTemplate(pageRootNs),
            "landing" => ProjectTemplates.LandingPageTemplate(pageRootNs),
            "login" => ProjectTemplates.LoginPageTemplate(pageRootNs),
            "dashboard" => ProjectTemplates.DashboardPageTemplate(pageRootNs),
            _ => ProjectTemplates.AppPageTemplate(pageRootNs)
        };
        var withNavigation = tabLabel.Length > 0;
        var topBarTitle = template == "login" ? "Sign in" : name;

        File.WriteAllText(
            Path.Combine(dir, "Program.cs"),
            ProjectTemplates.BootstrapTemplate(name, ns, theme.ToLowerInvariant(), width, height));
        var mainUsings = new List<string> { $"{pageRootNs}.Pages" };
        if (withNavigation)
        {
            mainUsings.Add($"{settingsRootNs}.Pages");
        }

        File.WriteAllText(
            Path.Combine(dir, "MainWindow.cs"),
            ProjectTemplates.MainWindowTemplate(
                name, ns, topBarTitle, starterPage, tabLabel, withNavigation, mainUsings));

        Directory.CreateDirectory(Path.Combine(dir, pageFolder));
        File.WriteAllText(Path.Combine(dir, pageFolder, $"{starterPage}.cs"), pageContent);
        if (withNavigation)
        {
            Directory.CreateDirectory(Path.Combine(dir, settingsFolder));
            File.WriteAllText(
                Path.Combine(dir, settingsFolder, "SettingsPage.cs"),
                ProjectTemplates.SettingsPageTemplate(settingsRootNs));
        }

        var routes = new List<(string PageName, string Path, string Namespace)>
        {
            (starterPage, RouteRegistry.ToPath(starterPage), $"{pageRootNs}.Pages")
        };
        if (withNavigation)
        {
            routes.Add(("SettingsPage", "/settings", $"{settingsRootNs}.Pages"));
        }

        File.WriteAllText(
            Path.Combine(dir, RouteRegistry.FileName),
            RouteRegistry.Create(ns, routes) + "\n");

        var folders = isFeatureBased
            ? new[]
            {
                "Components/Layouts", "Components/Shared", "Components/UI",
                "Core/Models", "Core/Interfaces", "Core/Services",
                "Infrastructure/Api", "Infrastructure/Storage", "Infrastructure/Services",
                "Configuration",
                $"Features/{pageFeature}/ViewModels", $"Features/{pageFeature}/Models",
                $"Features/{pageFeature}/Services", $"Features/{pageFeature}/Components"
            }
            : new[] { "Components", "ViewModels", "Models", "Services" };

        if (arch == MochiArchitecture.Clean)
        {
            folders = [.. folders, "Core/Results", "Core/Exceptions", "Infrastructure/Database"];
        }

        if (withNavigation)
        {
            folders = [.. folders, "Features/Settings/ViewModels", "Features/Settings/Models"];
        }

        foreach (var folder in folders)
        {
            Directory.CreateDirectory(Path.Combine(dir, folder.Replace('/', Path.DirectorySeparatorChar)));
        }

        if (isFeatureBased)
        {
            File.WriteAllText(
                Path.Combine(dir, "Configuration", "DependencyInjection.cs"),
                ProjectTemplates.DependencyInjectionTemplate(ns));
            File.WriteAllText(
                Path.Combine(dir, "Configuration", "AppSettings.cs"),
                ProjectTemplates.AppSettingsTemplate(ns));
        }

        foreach (var folder in new[] { "Images", "Icons", "Fonts", "Themes", "Localization" })
        {
            Directory.CreateDirectory(Path.Combine(dir, "Assets", folder));
        }

        File.WriteAllText(
            Path.Combine(dir, "Assets", "Localization", "Strings.resx"),
            ProjectTemplates.ResourceTemplate() + "\n");
        File.WriteAllText(
            Path.Combine(dir, "Assets", "Localization", "Strings.cs"),
            ProjectTemplates.ResourceAccessorTemplate(
                ns,
                $"{ns}.Assets.Localization",
                "Strings",
                $"{ns}.Assets.Localization.Strings") + "\n");

        if (!noReadme)
        {
            File.WriteAllText(
                Path.Combine(dir, "README.md"),
                ProjectTemplates.ReadmeTemplate(name, starterPage));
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
        ConsoleRenderer.Line("      ├── Routes.cs               # generated route table", ConsoleColor.Gray);
        ConsoleRenderer.Line(
            $"      ├── {(isFeatureBased ? "Features/" : "Pages/")}  ({architectureToken})",
            ConsoleColor.Gray);
        ConsoleRenderer.Line("      ├── Components/", ConsoleColor.Gray);
        if (isFeatureBased)
        {
            ConsoleRenderer.Line("      ├── Core/", ConsoleColor.Gray);
            ConsoleRenderer.Line("      ├── Infrastructure/", ConsoleColor.Gray);
            ConsoleRenderer.Line("      ├── Configuration/", ConsoleColor.Gray);
        }
        else
        {
            ConsoleRenderer.Line("      ├── ViewModels/", ConsoleColor.Gray);
            ConsoleRenderer.Line("      ├── Models/", ConsoleColor.Gray);
            ConsoleRenderer.Line("      ├── Services/", ConsoleColor.Gray);
        }

        ConsoleRenderer.Line("      └── Assets/", ConsoleColor.Gray);
        Console.WriteLine();
        ConsoleRenderer.Line("  Next steps:", ConsoleColor.Cyan);
        ConsoleRenderer.Line($"      cd {name}", ConsoleColor.White);
        ConsoleRenderer.Line("      mochi run", ConsoleColor.White);
        ConsoleRenderer.Line("      mochi dev                # hot reload", ConsoleColor.White);
        if (createSolution || solutionPath is not null)
        {
            Console.WriteLine();
            ConsoleRenderer.Line(
                $"      Solution: {(createSolution ? $"{name}.slnx" : solutionPath)}",
                ConsoleColor.Gray);
        }
        Console.WriteLine();

        if (createSolution)
        {
            if (!SolutionWorkflow.CreateAndAdd(
                name,
                parent,
                Path.Combine(dir, $"{name}.csproj")))
            {
                return 1;
            }
        }
        else if (solutionPath is not null)
        {
            var resolvedSolution = Path.GetFullPath(solutionPath);
            if (!SolutionWorkflow.Add(
                resolvedSolution,
                Path.Combine(dir, $"{name}.csproj")))
            {
                return 1;
            }
        }

        return 0;
    }
}
