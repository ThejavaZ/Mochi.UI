using System.CommandLine;

namespace Mochi.CLI;

/// <summary>Additional DX commands for Mochi.UI.</summary>
public static class ExtraCommands
{
    public static void AddExtraCommands(this RootCommand root)
    {
        root.Add(ListCommand(root));
        root.Add(TreeCommand());
        root.Add(MakeAllCommand());
    }

    private static Command ListCommand(RootCommand root)
    {
        var command = new Command("list", "List available commands");
        command.SetAction(_ =>
        {
            var groups = new (string Title, string[] Names)[]
            {
                ("Project", ["new", "create", "run", "dev", "build", "test", "clean"]),
                ("Generate", [
                    "make:page", "make:component", "make:viewmodel", "make:model",
                    "make:request", "make:enum", "make:config",
                    "make:service", "make:resource", "make:all"
                ]),
                ("Inspect", ["doctor", "analyze", "routes", "tree", "assets", "info", "version"]),
                ("Maintenance", ["add", "remove", "update", "format", "publish"])
            };

            Console.WriteLine();
            ConsoleRenderer.Line($"  Mochi CLI v{VersionResolver.Current}", ConsoleColor.White);
            Console.WriteLine();

            foreach (var (title, names) in groups)
            {
                ConsoleRenderer.Line($"  {title}:", ConsoleColor.Cyan);
                foreach (var name in names)
                {
                    var cmd = root.Subcommands.FirstOrDefault(c => c.Name == name);
                    if (cmd is null) continue;

                    var label = cmd.Aliases.Count > 0
                        ? $"{cmd.Name}, {string.Join(", ", cmd.Aliases)}"
                        : cmd.Name;
                    ConsoleRenderer.Line($"    {label,-42} {cmd.Description}", ConsoleColor.Gray);
                }

                Console.WriteLine();
            }
        });
        return command;
    }

    private static Command TreeCommand()
    {
        var command = new Command("tree", "Show the project file tree");
        command.SetAction(_ =>
        {
            var project = ProjectLocator.FindProject(Directory.GetCurrentDirectory());
            if (project is null)
            {
                ConsoleRenderer.Error("No .csproj found. Run this inside a Mochi project.");
                return;
            }

            var root = Path.GetDirectoryName(project)!;
            var rootName = Path.GetFileName(root);
            ConsoleRenderer.Line($"  {rootName}/", ConsoleColor.White);

            var entries = Directory.GetFileSystemEntries(root, "*", SearchOption.AllDirectories)
                .Where(e =>
                {
                    var relative = Path.GetRelativePath(root, e);
                    return relative.Split(Path.DirectorySeparatorChar)
                        .All(segment => segment is not ("bin" or "obj" or ".git"));
                })
                .OrderBy(e => e, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            foreach (var entry in entries)
            {
                var relative = Path.GetRelativePath(root, entry).Replace('\\', '/');
                var depth = relative.Count(c => c == '/');
                var indent = new string(' ', 4 + depth * 2);
                var isDir = Directory.Exists(entry);
                ConsoleRenderer.Line(
                    $"{indent}{(isDir ? "├── " : "")}{Path.GetFileName(entry)}",
                    isDir ? ConsoleColor.Cyan : ConsoleColor.Gray);
            }
        });
        return command;
    }

    private static Command MakeAllCommand()
    {
        var command = new Command("make:all", "Generate a Page, ViewModel and Model");
        var nameArg = new Argument<string>("name");
        command.Arguments.Add(nameArg);
        var outputOption = new Option<string>("--output", ["-o"])
        {
            Description = "Destination folder relative to the project root"
        };
        var dryRunOption = new Option<bool>("--dry-run")
        {
            Description = "Show target paths without writing files"
        };
        var featureOption = new Option<string>("--feature", ["-f"])
        {
            Description = "Feature folder for feature-based and clean architectures"
        };
        var projectOption = CliCommands.AddProjectOption(command);
        command.Options.Add(outputOption);
        command.Options.Add(dryRunOption);
        command.Options.Add(featureOption);

        command.SetAction(parseResult =>
        {
            var name = parseResult.GetValue(nameArg)!;
            var output = parseResult.GetValue(outputOption);
            var dryRun = parseResult.GetValue(dryRunOption);
            var feature = parseResult.GetValue(featureOption);
            var project = CliCommands.ResolveProject(parseResult.GetValue(projectOption));
            if (project is null)
            {
                return GeneratorService.Failure;
            }

            var dir = Path.GetDirectoryName(project)!;

            var results = new[]
            {
                GeneratorService.Generate(GeneratorKind.Page, $"{name}Page", output, dir, dryRun, feature: feature),
                GeneratorService.Generate(GeneratorKind.ViewModel, $"{name}ViewModel", output, dir, dryRun, feature: feature),
                GeneratorService.Generate(GeneratorKind.Model, name, output, dir, dryRun, feature: feature)
            };

            return results.Any(r => r != GeneratorService.Success)
                ? GeneratorService.Failure
                : GeneratorService.Success;
        });
        return command;
    }

    /// <summary>
    /// Detects mixed Mochi.UI package versions that cause NU1605 downgrades.
    /// </summary>
    public static string[] FindMixedPackageVersions(string projectPath)
    {
        var text = File.ReadAllText(projectPath);
        var versions = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("<PackageReference", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var package = ExtractAttribute(trimmed, "Include");
            var version = ExtractAttribute(trimmed, "Version");
            if (package is null || !package.StartsWith("Mochi.UI.", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!versions.TryGetValue(package, out var set))
            {
                set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                versions[package] = set;
            }

            if (version is not null)
            {
                set.Add(version);
            }
        }

        return versions
            .Where(kv => kv.Value.Count > 1)
            .Select(kv => $"{kv.Key} has multiple versions: {string.Join(", ", kv.Value)}")
            .ToArray();
    }

    private static string? ExtractAttribute(string line, string name)
    {
        var marker = $"{name}=\"";
        var start = line.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (start < 0) return null;
        start += marker.Length;
        var end = line.IndexOf('"', start);
        return end < 0 ? null : line[start..end];
    }
}
