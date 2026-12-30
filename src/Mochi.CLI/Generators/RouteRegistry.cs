namespace Mochi.CLI;

/// <summary>
/// Maintains the generated <c>Routes.cs</c> route table (ADR-0010).
/// Uses stable start/end markers so <c>mochi make:page</c> can append routes
/// without overwriting developer customisations.
/// </summary>
public static class RouteRegistry
{
    public const string StartMarker = "        // ROUTES:START";
    public const string EndMarker = "        // ROUTES:END";

    public static string FileName => "Routes.cs";

    public static string Create(string ns, IEnumerable<(string PageName, string Path)> routes)
    {
        var lines = routes.Select(r =>
            $"        NavigationService.Register<{r.PageName}>(\"{r.Path}\");");
        var body = string.Join(Environment.NewLine, lines);

        return $$"""
            using {{ns}}.Pages;
            using Mochi.UI.Navigation;

            namespace {{ns}};

            /// <summary>
            /// Generated route table. Edit freely to customise navigation.
            /// </summary>
            public static class AppRoutes
            {
                public static void Register()
                {
            {{StartMarker}}
            {{body}}
            {{EndMarker}}
                }
            }
            """;
    }

    /// <summary>Appends a route to an existing Routes.cs. Returns true if added.</summary>
    public static bool RegisterPage(string projectDir, string ns, string pageName)
    {
        var file = Path.Combine(projectDir, FileName);
        var path = ToPath(pageName);
        var line = $"        NavigationService.Register<{pageName}>(\"{path}\");";

        if (!File.Exists(file))
        {
            File.WriteAllText(file, Create(ns, [(pageName, path)]) + "\n");
            return true;
        }

        var content = File.ReadAllText(file);
        if (content.Contains(line, StringComparison.Ordinal))
        {
            return false;
        }

        if (!content.Contains(EndMarker, StringComparison.Ordinal))
        {
            return false; // customised file without markers — leave untouched
        }

        content = content.Replace(
            EndMarker,
            line + Environment.NewLine + EndMarker,
            StringComparison.Ordinal);

        File.WriteAllText(file, content);
        return true;
    }

    public static string ToPath(string pageName)
    {
        var name = pageName.EndsWith("Page", StringComparison.Ordinal)
            ? pageName[..^"Page".Length]
            : pageName;
        return "/" + char.ToLowerInvariant(name[0]) + name.Substring(1);
    }
}
