using System.CommandLine;
using System.Diagnostics;
using Mochi.CLI;

namespace Mochi.CLI;

public static partial class CliCommands
{
    private static void RegisterDiagnosticsCommands(RootCommand rootCommand)
    {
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
    }
}
