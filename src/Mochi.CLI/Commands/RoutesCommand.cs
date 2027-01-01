using System.CommandLine;
using System.Text.RegularExpressions;

namespace Mochi.CLI;

/// <summary>Lists routes declared in the generated Routes.cs table.</summary>
public static class RoutesCommand
{
    public static Command Create(
        Func<string?, string?> resolveProject,
        Func<Command, Option<string>> addProjectOption)
    {
        var command = new Command("routes", "List registered navigation routes");
        var projectOption = addProjectOption(command);

        command.SetAction(parseResult =>
        {
            var project = resolveProject(parseResult.GetValue(projectOption));
            if (project is null)
            {
                return GeneratorService.Failure;
            }

            var projectDir = Path.GetDirectoryName(project)!;
            var routesFile = Path.Combine(projectDir, RouteRegistry.FileName);
            if (!File.Exists(routesFile))
            {
                ConsoleRenderer.Error($"No {RouteRegistry.FileName} found in the project.");
                ConsoleRenderer.Hint("Run 'mochi make:page <name>' to register a route.");
                return GeneratorService.Failure;
            }

            var matches = Regex.Matches(
                File.ReadAllText(routesFile),
                """NavigationService\.Register<(\w+)>\("([^"]+)"\)""");

            if (matches.Count == 0)
            {
                ConsoleRenderer.Line("  No routes registered.", ConsoleColor.Gray);
                return GeneratorService.Success;
            }

            Console.WriteLine();
            ConsoleRenderer.Line("  Registered routes:", ConsoleColor.Cyan);
            foreach (Match match in matches)
            {
                ConsoleRenderer.Line(
                    $"    {match.Groups[2].Value,-24} {match.Groups[1].Value}",
                    ConsoleColor.Gray);
            }

            Console.WriteLine();
            return GeneratorService.Success;
        });

        return command;
    }
}
