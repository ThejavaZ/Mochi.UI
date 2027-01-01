namespace Mochi.CLI;

public enum GeneratorKind
{
    Component,
    Page,
    ViewModel,
    Model,
    Request,
    Enum,
    Config,
    Service
}

/// <summary>
/// File generation for <c>make:*</c> commands. Kept independent from
/// System.CommandLine so it can be unit-tested directly.
/// </summary>
public static class GeneratorService
{
    public const int Success = 0;
    public const int Failure = 1;

    /// <summary>
    /// Generates a file using project conventions or an explicit -o folder.
    /// Returns <see cref="Success"/> or <see cref="Failure"/>. Never overwrites
    /// an existing file.
    /// </summary>
    public static int Generate(
        GeneratorKind kind,
        string name,
        string? output,
        string workingDirectory,
        bool dryRun = false,
        string[]? enumValues = null,
        bool flags = false,
        string? feature = null)
    {
        if (!ProjectNameValidator.IsValidCSharpIdentifier(name))
        {
            ConsoleRenderer.Error($"'{name}' is not a valid C# identifier.");
            ConsoleRenderer.Hint(
                "Use letters, digits and underscores (not starting with a digit).");
            return Failure;
        }

        var project = ProjectLocator.FindProject(workingDirectory);
        if (project is null)
        {
            ConsoleRenderer.Error("No .csproj found. Run this inside a Mochi project.");
            return Failure;
        }

        var projectDir = Path.GetDirectoryName(project)!;
        var projectName = Path.GetFileNameWithoutExtension(project);
        var (_, template) = Resolve(kind, enumValues, flags);
        var architecture = ArchitectureInfo.Read(project);
        var relativeFolder = ArchitectureInfo.ResolveFolder(
            architecture,
            kind,
            name,
            output,
            feature);

        if (Path.IsPathRooted(relativeFolder))
        {
            ConsoleRenderer.Error("Output path must be relative to the project root.");
            return Failure;
        }

        var dir = Path.GetFullPath(Path.Combine(projectDir, relativeFolder));
        if (!dir.StartsWith(Path.GetFullPath(projectDir) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(dir, Path.GetFullPath(projectDir), StringComparison.OrdinalIgnoreCase))
        {
            ConsoleRenderer.Error("Output path must stay inside the project directory.");
            return Failure;
        }

        var filePath = Path.Combine(dir, $"{name}.cs");
        if (File.Exists(filePath))
        {
            ConsoleRenderer.Error($"File already exists: {RelativeTo(projectDir, filePath)}");
            return Failure;
        }

        var ns = BuildNamespace(projectName, relativeFolder);
        var relativePath = RelativeTo(projectDir, filePath);
        if (dryRun)
        {
            ConsoleRenderer.Line($"  Would create {relativePath}", ConsoleColor.Cyan);
            return Success;
        }

        Directory.CreateDirectory(dir);
        File.WriteAllText(filePath, template(name, ns));

        if (kind == GeneratorKind.Page)
        {
            RouteRegistry.RegisterPage(projectDir, ns, name);
        }

        ConsoleRenderer.Success($"Created {relativePath}");
        ConsoleRenderer.Hint(TipFor(kind, name));
        return Success;
    }

    private static (string DefaultFolder, Func<string, string, string> Template) Resolve(
        GeneratorKind kind,
        string[]? enumValues,
        bool flags) => kind switch
    {
        GeneratorKind.Component => ("Components", ProjectTemplates.ComponentTemplate),
        GeneratorKind.Page => ("Pages", ProjectTemplates.PageTemplate),
        GeneratorKind.ViewModel => ("ViewModels", ProjectTemplates.ViewModelTemplate),
        GeneratorKind.Model => ("Models", ProjectTemplates.ModelTemplate),
        GeneratorKind.Request => ("Models", ProjectTemplates.RequestTemplate),
        GeneratorKind.Config => ("Configuration", ProjectTemplates.ConfigTemplate),
        GeneratorKind.Enum => ("Models", (name, ns) =>
            ProjectTemplates.EnumTemplate(
                name,
                ns,
                enumValues is { Length: > 0 } ? enumValues : ["None", "First", "Second"],
                flags)),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    private static string TipFor(GeneratorKind kind, string name) => kind switch
    {
        GeneratorKind.Component => $"Use it from a page with {name}()",
        GeneratorKind.Page => $"Route registered as {RouteRegistry.ToPath(name)} — use NavigationService.GoTo<{name}>()",
        GeneratorKind.ViewModel =>
            "Uses [ObservableProperty] source generator (requires Mochi.UI.MVVM).",
        GeneratorKind.Model => "Plain domain/UI model with no persistence dependencies.",
        GeneratorKind.Request => "Use with FormController and the generated Validator.",
        GeneratorKind.Enum => "Typed enum for state, options and DTOs.",
        GeneratorKind.Config => "Register explicitly with Component.Services.AddSingleton(...).",
        _ => string.Empty
    };

    /// <summary>
    /// Derives a namespace from the project name and destination folder:
    /// <c>MyApp</c> + <c>ViewModels/Users</c> → <c>MyApp.ViewModels.Users</c>.
    /// </summary>
    public static string BuildNamespace(string projectName, string relativeFolder)
    {
        var cleanProject = SanitizeSegment(projectName);
        var segments = NormalizeRelativePath(relativeFolder)
            .Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries)
            .Select(SanitizeSegment)
            .Where(s => s.Length > 0);

        return string.Join('.', new[] { cleanProject }.Concat(segments));
    }

    private static string SanitizeSegment(string value)
    {
        var chars = value.Where((c, i) =>
            char.IsLetterOrDigit(c) || c == '_' || (i > 0 && c == '-')).ToArray();
        var text = new string(chars).Replace('-', '_');
        return text.Length > 0 && char.IsLetter(text[0]) ? text : string.Empty;
    }

    private static string NormalizeRelativePath(string path) =>
        path.Replace('\\', '/').Trim('/', ' ', '.');

    private static string RelativeTo(string baseDir, string filePath) =>
        Path.GetRelativePath(baseDir, filePath).Replace('\\', '/');
}
