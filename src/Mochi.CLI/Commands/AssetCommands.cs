using System.CommandLine;
using System.Text.RegularExpressions;

namespace Mochi.CLI;

/// <summary>Resource, asset validation and project inspection commands.</summary>
public static class AssetCommands
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp", ".svg",
        ".ttf", ".otf",
        ".resx", ".json", ".cs"
    };

    public static void AddAssetCommands(this RootCommand root)
    {
        root.Add(MakeResourceCommand());
        root.Add(AssetsCommand());
        root.Add(InfoCommand());
    }

    private static Command MakeResourceCommand()
    {
        var command = new Command("make:resource", "Create a localization resource file");
        command.Aliases.Add("mr");
        command.Aliases.Add("make:strings");
        var nameArg = new Argument<string>("name");
        command.Arguments.Add(nameArg);
        var outputOption = new Option<string>("--output", ["-o"])
        {
            Description = "Destination folder relative to the project root"
        };
        var dryRunOption = new Option<bool>("--dry-run")
        {
            Description = "Show target path without writing files"
        };
        var projectOption = CliCommands.AddProjectOption(command);
        command.Options.Add(outputOption);
        command.Options.Add(dryRunOption);
        command.SetAction(parseResult =>
        {
            var name = parseResult.GetValue(nameArg)!;
            var output = parseResult.GetValue(outputOption);
            var projectOptionValue = CliCommands.ResolveProject(parseResult.GetValue(projectOption));
            if (projectOptionValue is null)
            {
                return GeneratorService.Failure;
            }
            if (!ProjectNameValidator.IsValidCSharpIdentifier(name))
            {
                ConsoleRenderer.Error($"'{name}' is not a valid resource name.");
                return GeneratorService.Failure;
            }

            var projectDir = Path.GetDirectoryName(projectOptionValue)!;
            var relativeFolder = string.IsNullOrWhiteSpace(output)
                ? "Assets/Localization"
                : output.Replace('\\', '/').Trim('/', ' ', '.');
            if (Path.IsPathRooted(relativeFolder))
            {
                ConsoleRenderer.Error("Output path must be relative to the project root.");
                return GeneratorService.Failure;
            }

            var dir = Path.GetFullPath(Path.Combine(projectDir, relativeFolder));
            if (!dir.StartsWith(Path.GetFullPath(projectDir) + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(dir, Path.GetFullPath(projectDir), StringComparison.OrdinalIgnoreCase))
            {
                ConsoleRenderer.Error("Output path must stay inside the project directory.");
                return GeneratorService.Failure;
            }

            var file = Path.Combine(dir, $"{name}.resx");
            var accessor = Path.Combine(dir, $"{name}.cs");
            var relativeFile = Path.GetRelativePath(projectDir, file).Replace('\\', '/');
            if (File.Exists(file) || File.Exists(accessor))
            {
                ConsoleRenderer.Error($"Resource already exists: {relativeFile}");
                return GeneratorService.Failure;
            }

            if (parseResult.GetValue(dryRunOption))
            {
                ConsoleRenderer.Line($"  Would create {relativeFile}", ConsoleColor.Cyan);
                ConsoleRenderer.Line(
                    $"  Would create {Path.GetRelativePath(projectDir, accessor).Replace('\\', '/')}",
                    ConsoleColor.Cyan);
                return GeneratorService.Success;
            }

            Directory.CreateDirectory(dir);
            File.WriteAllText(file, ProjectTemplates.ResourceTemplate() + "\n");
            var projectName = Path.GetFileNameWithoutExtension(projectOptionValue);
            var resourceNamespace = GeneratorService.BuildNamespace(projectName, relativeFolder);
            var baseName = resourceNamespace + "." + name;
            File.WriteAllText(
                accessor,
                ProjectTemplates.ResourceAccessorTemplate(
                    projectName,
                    resourceNamespace,
                    name,
                    baseName) + "\n");
            ConsoleRenderer.Success($"Created {relativeFile}");
            ConsoleRenderer.Hint("Add strings with <data name=\"Key\"><value>Text</value></data>.");
            return GeneratorService.Success;
        });
        return command;
    }

    private static Command AssetsCommand()
    {
        var command = new Command("assets", "Validate application assets and references");
        var projectOption = CliCommands.AddProjectOption(command);
        command.SetAction(parseResult =>
        {
            var project = CliCommands.ResolveProject(parseResult.GetValue(projectOption));
            return project is null
                ? GeneratorService.Failure
                : ValidateAssets(Path.GetDirectoryName(project)!);
        });
        return command;
    }

    public static int ValidateAssets(string workingDirectory)
    {
        var project = ProjectLocator.FindProject(workingDirectory);
        if (project is null)
        {
            ConsoleRenderer.Error("No .csproj found. Run this inside a Mochi project.");
            return GeneratorService.Failure;
        }

        var projectDir = Path.GetDirectoryName(project)!;
        var assetsDir = Path.Combine(projectDir, "Assets");
        var errors = new List<string>();

        if (!Directory.Exists(assetsDir))
        {
            ConsoleRenderer.Error("Assets/ directory is missing.");
            return GeneratorService.Failure;
        }

        var files = Directory.GetFiles(assetsDir, "*", SearchOption.AllDirectories);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var relativePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            var relative = Path.GetRelativePath(projectDir, file).Replace('\\', '/');
            relativePaths.Add(relative);
            var extension = Path.GetExtension(file);
            if (!AllowedExtensions.Contains(extension))
            {
                errors.Add($"Unsupported asset type '{extension}': {relative}");
            }

            if (!seen.Add(Path.GetFileName(file)))
            {
                errors.Add($"Duplicate asset name: {relative}");
            }
        }

        var references = Directory.GetFiles(projectDir, "*.cs", SearchOption.AllDirectories)
            .Where(path =>
            {
                var rel = Path.GetRelativePath(projectDir, path).Replace('\\', '/');
                return !rel.StartsWith("obj/", StringComparison.OrdinalIgnoreCase) &&
                       !rel.StartsWith("bin/", StringComparison.OrdinalIgnoreCase);
            });

        foreach (var file in references)
        {
            var content = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(
                         content,
                         """(?:Image|UseFont)\(\s*"([^"]+)"\s*\)"""))
            {
                var asset = match.Groups[1].Value.Replace('\\', '/').TrimStart('/');
                if (asset.Contains("..", StringComparison.Ordinal))
                {
                    errors.Add($"Asset path escapes project root: {asset}");
                    continue;
                }

                if (!relativePaths.Contains(asset))
                {
                    errors.Add($"Referenced asset not found: {asset}");
                }
            }
        }

        if (errors.Count > 0)
        {
            foreach (var error in errors)
            {
                ConsoleRenderer.Error(error);
            }

            return GeneratorService.Failure;
        }

        ConsoleRenderer.Success($"Validated {files.Length} asset(s) in Assets/.");
        return GeneratorService.Success;
    }

    private static Command InfoCommand()
    {
        var command = new Command("info", "Show project, solution and asset information");
        var projectOption = CliCommands.AddProjectOption(command);
        command.SetAction(parseResult =>
        {
            var project = CliCommands.ResolveProject(parseResult.GetValue(projectOption));
            return project is null
                ? GeneratorService.Failure
                : ShowInfo(Path.GetDirectoryName(project)!);
        });
        return command;
    }

    public static int ShowInfo(string workingDirectory)
    {
        Console.WriteLine();
        ConsoleRenderer.Line($"  Mochi CLI v{VersionResolver.Current}", ConsoleColor.White);
        ConsoleRenderer.Line($"  .NET {Environment.Version}", ConsoleColor.Gray);

        var project = ProjectLocator.FindProject(workingDirectory);
        if (project is null)
        {
            ConsoleRenderer.Hint("No project in the current directory.");
            return GeneratorService.Success;
        }

        var projectDir = Path.GetDirectoryName(project)!;
        var solution = ProjectLocator.FindSolution(projectDir);
        ConsoleRenderer.Line($"  Project:   {Path.GetFileName(project)}", ConsoleColor.Gray);
        ConsoleRenderer.Line(
            $"  Solution:  {(solution is null ? "none" : Path.GetFileName(solution))}",
            ConsoleColor.Gray);
        ConsoleRenderer.Line(
            $"  Architecture: {ArchitectureInfo.Token(ArchitectureInfo.Read(project))}",
            ConsoleColor.Gray);

        var csproj = File.ReadAllText(project);
        var packages = Regex.Matches(
                csproj,
                """<PackageReference\s+Include="([^"]+)"\s+Version="([^"]+)"\s*/>""")
            .Where(m => m.Groups[1].Value.StartsWith("Mochi.", StringComparison.OrdinalIgnoreCase))
            .Select(m => $"{m.Groups[1].Value}@{m.Groups[2].Value}")
            .ToArray();
        ConsoleRenderer.Line(
            $"  Packages:  {(packages.Length == 0 ? "none" : string.Join(", ", packages))}",
            ConsoleColor.Gray);

        var program = Path.Combine(projectDir, "Program.cs");
        if (File.Exists(program))
        {
            var theme = Regex.Match(
                File.ReadAllText(program),
                @"\.UseTheme\(ThemeMode\.(\w+)\)");
            if (theme.Success)
            {
                ConsoleRenderer.Line($"  Theme:     {theme.Groups[1].Value}", ConsoleColor.Gray);
            }
        }

        var assetsDir = Path.Combine(projectDir, "Assets");
        var assetCount = Directory.Exists(assetsDir)
            ? Directory.GetFiles(assetsDir, "*", SearchOption.AllDirectories).Length
            : 0;
        var serviceCount = Directory.Exists(Path.Combine(projectDir, "Services"))
            ? Directory.GetFiles(Path.Combine(projectDir, "Services"), "*.cs", SearchOption.AllDirectories).Length
            : 0;
        ConsoleRenderer.Line($"  Assets:    {assetCount}", ConsoleColor.Gray);
        ConsoleRenderer.Line($"  Services:  {serviceCount}", ConsoleColor.Gray);
        Console.WriteLine();
        return GeneratorService.Success;
    }
}
