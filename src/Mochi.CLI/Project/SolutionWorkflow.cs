using System.Diagnostics;

namespace Mochi.CLI;

internal static class SolutionWorkflow
{
    public static bool CreateAndAdd(string solutionName, string directory, string project)
    {
        var result = Run(
            "dotnet",
            $"new sln --name \"{solutionName}\" --output \"{directory}\" --format slnx");
        if (result.ExitCode != 0)
        {
            ConsoleRenderer.Error($"Could not create solution '{solutionName}.slnx'.");
            ConsoleRenderer.Hint(result.Error.Trim());
            return false;
        }

        var solution = Path.Combine(directory, $"{solutionName}.slnx");
        return Add(solution, project);
    }

    public static bool Add(string solutionPath, string projectPath)
    {
        if (!File.Exists(solutionPath))
        {
            ConsoleRenderer.Error($"Solution '{solutionPath}' does not exist.");
            ConsoleRenderer.Hint("Use --sln to create a new solution.");
            return false;
        }

        var result = Run(
            "dotnet",
            $"sln \"{solutionPath}\" add \"{projectPath}\"");
        if (result.ExitCode != 0)
        {
            ConsoleRenderer.Error(
                $"Could not add project '{Path.GetFileName(projectPath)}' to " +
                $"'{Path.GetFileName(solutionPath)}'.");
            ConsoleRenderer.Hint(result.Error.Trim());
            return false;
        }

        ConsoleRenderer.Line(
            $"  ✓ Added {Path.GetFileName(projectPath)} to {Path.GetFileName(solutionPath)}.",
            ConsoleColor.Green);
        return true;
    }

    private static (int ExitCode, string Output, string Error) Run(
        string fileName,
        string arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(fileName, arguments)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        });

        if (process is null)
        {
            return (-1, "", $"Could not start {fileName}.");
        }

        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, output, error);
    }
}
