using System.Reflection;

namespace Mochi.CLI;

/// <summary>
/// Resolves the CLI and framework package version from assembly metadata.
/// Release builds receive the version through MSBuild, so the CLI never needs
/// a second hardcoded package version.
/// </summary>
public static class VersionResolver
{
    public static string Current
    {
        get
        {
            var value = typeof(VersionResolver).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion;

            if (string.IsNullOrWhiteSpace(value))
            {
                value = typeof(VersionResolver).Assembly.GetName().Version?.ToString();
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                return "0.0.0";
            }

            // Source Link may append a commit hash with '+'. That suffix is
            // useful for diagnostics but is not a package dependency version.
            return value.Split('+', 2)[0];
        }
    }
}
