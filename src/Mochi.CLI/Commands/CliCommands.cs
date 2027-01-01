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
        AddExtendedGenerator(rootCommand, "make:request", "Generate a request DTO and validator", ["mreq"], GeneratorKind.Request);
        AddExtendedGenerator(rootCommand, "make:enum", "Generate a C# enum", ["me"], GeneratorKind.Enum);
        AddExtendedGenerator(rootCommand, "make:config", "Generate configuration options", ["mcfg"], GeneratorKind.Config);
        AddUpdateCommand(rootCommand);
        AddRoutesCommand(rootCommand);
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

    internal static string? ResolveProject(string? projectOption)
    {
        if (string.IsNullOrWhiteSpace(projectOption))
        {
            return FindProject();
        }

        var path = Path.GetFullPath(projectOption);
        if (!File.Exists(path))
        {
            ConsoleRenderer.Error($"Project not found: {projectOption}");
            return null;
        }

        return path;
    }

    internal static Option<string> AddProjectOption(Command command)
    {
        var option = new Option<string>("--project", ["-p"])
        {
            Description = "Path to the .csproj file (defaults to current directory)"
        };
        command.Options.Add(option);
        return option;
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
        var dryRunOption = new Option<bool>("--dry-run")
        {
            Description = "Show the target path without writing files"
        };
        var featureOption = new Option<string>("--feature", ["-f"])
        {
            Description = "Feature folder for feature-based and clean architectures"
        };
        var projectOption = AddProjectOption(command);
        command.Options.Add(outputOption);
        command.Options.Add(dryRunOption);
        command.Options.Add(featureOption);

        command.SetAction(parseResult =>
        {
            var project = ResolveProject(parseResult.GetValue(projectOption));
            if (project is null)
            {
                return GeneratorService.Failure;
            }

            return GeneratorService.Generate(
                kind,
                parseResult.GetValue(nameArg)!,
                parseResult.GetValue(outputOption),
                Path.GetDirectoryName(project)!,
                parseResult.GetValue(dryRunOption),
                feature: parseResult.GetValue(featureOption));
        });

        root.Subcommands.Add(command);
    }

    private static void AddExtendedGenerator(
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
        var dryRunOption = new Option<bool>("--dry-run")
        {
            Description = "Show the target path without writing files"
        };
        var featureOption = new Option<string>("--feature", ["-f"])
        {
            Description = "Feature folder for feature-based and clean architectures"
        };
        var projectOption = AddProjectOption(command);
        command.Options.Add(outputOption);
        command.Options.Add(dryRunOption);
        command.Options.Add(featureOption);

        Option<string>? valuesOption = null;
        Option<bool>? flagsOption = null;
        if (kind == GeneratorKind.Enum)
        {
            valuesOption = new Option<string>("--values")
            {
                Description = "Comma-separated enum members"
            };
            flagsOption = new Option<bool>("--flags")
            {
                Description = "Generate a [Flags] enum with power-of-two values"
            };
            command.Options.Add(valuesOption);
            command.Options.Add(flagsOption);
        }

        command.SetAction(parseResult =>
        {
            var project = ResolveProject(parseResult.GetValue(projectOption));
            if (project is null)
            {
                return GeneratorService.Failure;
            }

            var values = valuesOption is null ? null : parseResult.GetValue(valuesOption);
            var flags = flagsOption is not null && parseResult.GetValue(flagsOption);
            return GeneratorService.Generate(
                kind,
                parseResult.GetValue(nameArg)!,
                parseResult.GetValue(outputOption),
                Path.GetDirectoryName(project)!,
                parseResult.GetValue(dryRunOption),
                string.IsNullOrWhiteSpace(values)
                    ? null
                    : values.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries),
                flags,
                parseResult.GetValue(featureOption));
        });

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
        var dryRunOption = new Option<bool>("--dry-run")
        {
            Description = "Show the target path without writing files"
        };
        var featureOption = new Option<string>("--feature", ["-f"])
        {
            Description = "Feature folder for feature-based and clean architectures"
        };
        var projectOption = AddProjectOption(command);
        command.Options.Add(outputOption);
        command.Options.Add(interfaceOption);
        command.Options.Add(dryRunOption);
        command.Options.Add(featureOption);
        command.SetAction(parseResult =>
        {
            var project = ResolveProject(parseResult.GetValue(projectOption));
            if (project is null)
            {
                return GeneratorService.Failure;
            }

            return ServiceGenerator.Generate(
                parseResult.GetValue(nameArg)!,
                parseResult.GetValue(outputOption),
                parseResult.GetValue(interfaceOption),
                Path.GetDirectoryName(project)!,
                parseResult.GetValue(dryRunOption),
                parseResult.GetValue(featureOption));
        });
        root.Subcommands.Add(command);
    }

    private static void AddUpdateCommand(RootCommand root) =>
        root.Subcommands.Add(UpdateCommand.Create(ResolveProject, AddProjectOption, RunCommand, RunProcess));

    private static void AddRoutesCommand(RootCommand root) =>
        root.Subcommands.Add(RoutesCommand.Create(ResolveProject, AddProjectOption));
}
