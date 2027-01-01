using System.CommandLine;
using System.Diagnostics;
using Mochi.CLI;

namespace Mochi.CLI;

/// <summary>Registers all Mochi CLI commands and owns shared helpers.</summary>
public static partial class CliCommands
{
    public static RootCommand Create()
    {
        var rootCommand = new RootCommand(
            "Mochi CLI - Cross-platform declarative UI framework for .NET");
        RegisterProjectCommands(rootCommand);
        RegisterMaintenanceCommands(rootCommand);
        RegisterDiagnosticsCommands(rootCommand);
        rootCommand.AddExtraCommands();
        rootCommand.AddAssetCommands();
        AddServiceCommand(rootCommand);
        return rootCommand;
    }

    private static string CliVersion() => VersionResolver.Current;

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

        command.SetAction(parseResult => GeneratorService.Generate(
            kind,
            parseResult.GetValue(nameArg)!,
            parseResult.GetValue(outputOption),
            Directory.GetCurrentDirectory()));

        root.Subcommands.Add(command);
    }

    private static void AddServiceCommand(RootCommand root)
    {
        var command = new Command("make:service", "Generate an API or application service");
        command.Aliases.Add("ms");
        var nameArg = new Argument<string>("name");
        command.Arguments.Add(nameArg);
        var outputOption = new Option<string>("--output", ["-o"])
        {
            Description = "Destination folder relative to the project root"
        };
        var interfaceOption = new Option<bool>("--interface")
        {
            Description = "Also generate an interface for the service"
        };
        command.Options.Add(outputOption);
        command.Options.Add(interfaceOption);
        command.SetAction(parseResult => ServiceGenerator.Generate(
            parseResult.GetValue(nameArg)!,
            parseResult.GetValue(outputOption),
            parseResult.GetValue(interfaceOption),
            Directory.GetCurrentDirectory()));
        root.Subcommands.Add(command);
    }
}
