using System.CommandLine;
using System.Diagnostics;
using Mochi.CLI;

namespace Mochi.CLI;

public static partial class CliCommands
{
    private static void RegisterMaintenanceCommands(RootCommand rootCommand)
    {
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
    var publishCommand = new Command("publish", "Pack Mochi.UI packages (publishing runs in GitHub Actions)");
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
    }
}
