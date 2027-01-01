using System.CommandLine;
using System.Text.RegularExpressions;

namespace Mochi.CLI;

/// <summary>Aligns Mochi.UI package versions with the installed CLI version.</summary>
public static class UpdateCommand
{
    public delegate bool CommandRunner(string command, string args, out string output);

    public static Command Create(
        Func<string?, string?> resolveProject,
        Func<Command, Option<string>> addProjectOption,
        CommandRunner runCommand,
        Action<string, string> runProcess)
    {
        var command = new Command("update", "Update Mochi.UI packages to the current CLI version");
        var dryRun = new Option<bool>("--dry-run")
        {
            Description = "Show changes without writing files"
        };
        var tool = new Option<bool>("--tool")
        {
            Description = "Also update the global Mochi.CLI tool"
        };
        var all = new Option<bool>("--all")
        {
            Description = "Also update all outdated NuGet packages (explicit opt-in)"
        };
        var projectOption = addProjectOption(command);
        command.Options.Add(dryRun);
        command.Options.Add(tool);
        command.Options.Add(all);

        command.SetAction(parseResult =>
        {
            var project = resolveProject(parseResult.GetValue(projectOption));
            if (project is null)
            {
                return GeneratorService.Failure;
            }

            var isDryRun = parseResult.GetValue(dryRun);
            var version = VersionResolver.Current;

            if (parseResult.GetValue(all))
            {
                UpdateAllPackages(project, isDryRun, runCommand, runProcess);
            }

            var content = File.ReadAllText(project);
            var updated = Regex.Replace(
                content,
                """(<PackageReference\s+Include="Mochi\.UI\.[^"]+"\s+Version=")[^"]+("\s*/>)""",
                $"${{1}}{version}${{2}}");

            if (updated == content)
            {
                ConsoleRenderer.Line(
                    $"  All Mochi.UI packages are already at {version}.",
                    ConsoleColor.Gray);
            }
            else if (isDryRun)
            {
                ConsoleRenderer.Line($"  Would align Mochi.UI packages to {version}.", ConsoleColor.Cyan);
            }
            else
            {
                File.WriteAllText(project, updated);
                ConsoleRenderer.Success($"Aligned Mochi.UI packages to {version}.");
            }

            if (parseResult.GetValue(tool))
            {
                if (isDryRun)
                {
                    ConsoleRenderer.Line("  Would run: dotnet tool update --global Mochi.CLI", ConsoleColor.Cyan);
                }
                else
                {
                    runProcess("dotnet", "tool update --global Mochi.CLI");
                }
            }

            return GeneratorService.Success;
        });

        return command;
    }

    private static void UpdateAllPackages(
        string project,
        bool dryRun,
        CommandRunner runCommand,
        Action<string, string> runProcess)
    {
        if (!runCommand("dotnet", $"list \"{project}\" package --outdated", out var output))
        {
            ConsoleRenderer.Error("Could not query outdated NuGet packages.");
            return;
        }

        var outdated = new List<string>();
        foreach (var line in output.Split('\n'))
        {
            var match = Regex.Match(line.Trim(), @"^(\S+)\s+(\S+)\s+(\S+)\s+(\S+)\s*$");
            if (!match.Success)
            {
                continue;
            }

            var package = match.Groups[1].Value;
            var requested = match.Groups[2].Value;
            var latest = match.Groups[4].Value;
            if (requested != latest && !requested.Contains('*'))
            {
                outdated.Add(package);
            }
        }

        if (outdated.Count == 0)
        {
            ConsoleRenderer.Line("  All NuGet packages are up to date.", ConsoleColor.Gray);
            return;
        }

        foreach (var package in outdated)
        {
            if (dryRun)
            {
                ConsoleRenderer.Line($"  Would update {package}", ConsoleColor.Cyan);
            }
            else
            {
                runProcess("dotnet", $"add \"{project}\" package {package}");
                ConsoleRenderer.Success($"Updated {package}");
            }
        }
    }
}
