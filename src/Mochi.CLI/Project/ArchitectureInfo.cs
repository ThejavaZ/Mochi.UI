using System.Text.RegularExpressions;

namespace Mochi.CLI;

public enum MochiArchitecture
{
    Simple,
    FeatureBased,
    Clean
}

/// <summary>Reads and applies the project's architecture convention.</summary>
public static class ArchitectureInfo
{
    public static MochiArchitecture Read(string projectPath)
    {
        if (!File.Exists(projectPath))
        {
            return MochiArchitecture.Simple;
        }

        var match = Regex.Match(
            File.ReadAllText(projectPath),
            @"<MochiArchitecture>\s*([^<]+?)\s*</MochiArchitecture>");
        var token = match.Success
            ? match.Groups[1].Value.Replace("-", "", StringComparison.Ordinal)
                   .Replace("_", "", StringComparison.Ordinal)
            : "";
        return Enum.TryParse<MochiArchitecture>(token, true, out var value)
            ? value
            : MochiArchitecture.Simple;
    }

    public static string Token(MochiArchitecture architecture) => architecture switch
    {
        MochiArchitecture.FeatureBased => "feature-based",
        MochiArchitecture.Clean => "clean",
        _ => "simple"
    };

    public static bool TryParse(string? value, out MochiArchitecture architecture)
    {
        switch (value?.ToLowerInvariant())
        {
            case null:
            case "simple":
                architecture = MochiArchitecture.Simple;
                return true;
            case "feature-based":
            case "feature_based":
                architecture = MochiArchitecture.FeatureBased;
                return true;
            case "clean":
                architecture = MochiArchitecture.Clean;
                return true;
            default:
                architecture = MochiArchitecture.Simple;
                return false;
        }
    }

    /// <summary>Derives a feature folder name from a widget name.</summary>
    public static string DeriveFeature(string name)
    {
        foreach (var suffix in new[]
                 {
                     "ViewModel", "Request", "Service", "Config", "Options",
                     "Page", "Model", "Enum", "Component"
                 })
        {
            if (name.Length > suffix.Length &&
                name.EndsWith(suffix, StringComparison.Ordinal))
            {
                return name[..^suffix.Length];
            }
        }

        return name;
    }

    /// <summary>
    /// Resolves the destination folder for a generator based on the project's
    /// architecture. Returns a path relative to the project root.
    /// </summary>
    public static string ResolveFolder(
        MochiArchitecture architecture,
        GeneratorKind kind,
        string name,
        string? output,
        string? feature)
    {
        if (!string.IsNullOrWhiteSpace(output))
        {
            return output.Replace('\\', '/').Trim('/', ' ', '.');
        }

        if (architecture == MochiArchitecture.Simple)
        {
            return kind switch
            {
                GeneratorKind.Page => "Pages",
                GeneratorKind.Component => "Components",
                GeneratorKind.ViewModel => "ViewModels",
                GeneratorKind.Model or GeneratorKind.Request or GeneratorKind.Enum => "Models",
                GeneratorKind.Config => "Configuration",
                GeneratorKind.Service => "Services",
                _ => "Services"
            };
        }

        if (kind == GeneratorKind.Config)
        {
            return "Configuration";
        }

        var featureName = string.IsNullOrWhiteSpace(feature)
            ? DeriveFeature(name)
            : feature.Replace('\\', '/').Trim('/', ' ', '.');

        if (kind == GeneratorKind.Component && string.IsNullOrWhiteSpace(feature))
        {
            return "Components/UI";
        }

        var section = kind switch
        {
            GeneratorKind.Page => "Pages",
            GeneratorKind.ViewModel => "ViewModels",
            GeneratorKind.Model or GeneratorKind.Request or GeneratorKind.Enum => "Models",
            _ => "Services"
        };

        return $"Features/{featureName}/{section}";
    }
}
