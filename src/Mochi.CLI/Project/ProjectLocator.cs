namespace Mochi.CLI;

public static class ProjectLocator
{
    public static string? FindProject(string startDirectory)
    {
        var directory = Path.GetFullPath(startDirectory);

        while (directory is not null)
        {
            var projects = Directory.GetFiles(directory, "*.csproj");
            if (projects.Length > 0)
            {
                return projects[0];
            }

            directory = Path.GetDirectoryName(directory);
        }

        return null;
    }

    public static string? FindSolution(string startDirectory)
    {
        var directory = Path.GetFullPath(startDirectory);

        while (directory is not null)
        {
            var solution = Directory.GetFiles(directory, "*.slnx")
                .Concat(Directory.GetFiles(directory, "*.sln"))
                .FirstOrDefault();

            if (solution is not null)
            {
                return solution;
            }

            directory = Path.GetDirectoryName(directory);
        }

        return null;
    }
}
