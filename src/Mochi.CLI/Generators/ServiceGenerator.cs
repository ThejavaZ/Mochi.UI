namespace Mochi.CLI;

/// <summary>Generates services for API clients and application infrastructure.</summary>
public static class ServiceGenerator
{
    public static int Generate(
        string name,
        string? output,
        bool withInterface,
        string workingDirectory,
        bool dryRun = false,
        string? feature = null)
    {
        if (!ProjectNameValidator.IsValidCSharpIdentifier(name))
        {
            ConsoleRenderer.Error($"'{name}' is not a valid C# identifier.");
            return GeneratorService.Failure;
        }

        var project = ProjectLocator.FindProject(workingDirectory);
        if (project is null)
        {
            ConsoleRenderer.Error("No .csproj found. Run this inside a Mochi project.");
            return GeneratorService.Failure;
        }

        var projectDir = Path.GetDirectoryName(project)!;
        var architecture = ArchitectureInfo.Read(project);
        var relativeFolder = ArchitectureInfo.ResolveFolder(
            architecture,
            GeneratorKind.Service,
            name,
            output,
            feature);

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

        var ns = GeneratorService.BuildNamespace(
            Path.GetFileNameWithoutExtension(project),
            relativeFolder);
        var servicePath = Path.Combine(dir, $"{name}.cs");
        var interfacePath = Path.Combine(dir, $"I{name}.cs");

        if (File.Exists(servicePath) || (withInterface && File.Exists(interfacePath)))
        {
            ConsoleRenderer.Error($"Service '{name}' already exists in {relativeFolder}.");
            return GeneratorService.Failure;
        }

        var relativeService = Path.GetRelativePath(projectDir, servicePath).Replace('\\', '/');
        if (dryRun)
        {
            ConsoleRenderer.Line($"  Would create {relativeService}", ConsoleColor.Cyan);
            if (withInterface)
            {
                ConsoleRenderer.Line(
                    $"  Would create {Path.GetRelativePath(projectDir, interfacePath).Replace('\\', '/')}",
                    ConsoleColor.Cyan);
            }

            return GeneratorService.Success;
        }

        Directory.CreateDirectory(dir);
        if (withInterface)
        {
            File.WriteAllText(interfacePath, ProjectTemplates.ServiceInterfaceTemplate(name, ns));
        }

        File.WriteAllText(
            servicePath,
            ProjectTemplates.NamedServiceTemplate(name, ns, withInterface));

        ConsoleRenderer.Success($"Created {relativeService}");
        ConsoleRenderer.Hint(
            "Register explicitly with Component.Services.AddSingleton(new " +
            $"{name}(httpClient));");
        return GeneratorService.Success;
    }
}
