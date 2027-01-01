namespace Mochi.CLI;

/// <summary>Templates for <c>mochi new</c> and <c>mochi make:*</c>.</summary>
public static class ProjectTemplates
{
    public static string ComponentTemplate(string name, string ns) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}};

    public sealed class {{name}} : Component
    {
        public override Widget Build() =>
            Column(
                Text("{{name}}"));
    }
    """;

    public static string PageTemplate(string name, string ns) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Controls;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}};

    public sealed class {{name}} : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty
                    .FillMaxSize()
                    .Padding(24),
                Text("{{name}}", 28));
    }
    """;

    public static string ViewModelTemplate(string name, string ns) => $$"""
    using Mochi.UI.MVVM;

    namespace {{ns}};

    public partial class {{name}} : ViewModel
    {
        [ObservableProperty]
        private string _title = "";
    }
    """;

    /// <summary>Plain domain/UI model. No persistence attributes or EF dependency.</summary>
    public static string ModelTemplate(string name, string ns) => $$"""
    namespace {{ns}};

    /// <summary>Represents a {{name}} in the UI/domain layer.</summary>
    public sealed record {{name}};
    """;

    public static string ServiceTemplate(string name, string ns) => $$"""
    namespace {{ns}};

    /// <summary>Application service for {{name}}.</summary>
    public sealed class {{name}}
    {
        private readonly HttpClient _httpClient;

        public {{name}}(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
    }
    """;

    public static string ServiceInterfaceTemplate(string name, string ns) => $$"""
    namespace {{ns}};

    public interface I{{name}}
    {
    }
    """;

    public static string NamedServiceTemplate(string name, string ns, bool withInterface) =>
        withInterface
            ? $$"""
                namespace {{ns}};

                /// <summary>Application service for {{name}}.</summary>
                public sealed class {{name}}(HttpClient httpClient) : I{{name}}
                {
                    private readonly HttpClient _httpClient = httpClient;
                }
                """
            : ServiceTemplate(name, ns);

    public static string RequestTemplate(string name, string ns) => $$"""
    namespace {{ns}};

    /// <summary>Request payload for {{name}}.</summary>
    public sealed record {{name}}
    {
        public string Title { get; init; } = "";
    }

    /// <summary>Validation rules for {{name}}.</summary>
    public sealed class {{name}}Validator
    {
        public Mochi.UI.MVVM.Validator Rules { get; } =
            new Mochi.UI.MVVM.Validator()
                .Required(nameof({{name}}.Title));

        public Mochi.UI.MVVM.ValidationResult Validate({{name}} request) =>
            Rules.Validate(request);
    }
    """;

    public static string EnumTemplate(
        string name,
        string ns,
        string[] values,
        bool flags) => $$"""
    namespace {{ns}};
    {{(flags ? "\n[System.Flags]" : "")}}
    public enum {{name}}
    {
    {{string.Join(",\n", values.Select((value, index) =>
        $"    {SanitizeEnumMember(value)} = {(flags ? 1 << index : index + 1)}"))}}
    }
    """;

    public static string ConfigTemplate(string name, string ns) => $$"""
    namespace {{ns}};

    /// <summary>Application configuration for {{name}}.</summary>
    public sealed class {{name}}
    {
        public bool IsEnabled { get; init; } = true;
    }
    """;

    private static string SanitizeEnumMember(string value)
    {
        var chars = value.Where((c, i) =>
            char.IsLetterOrDigit(c) || c == '_' || (i > 0 && c == '-')).ToArray();
        var text = new string(chars).Replace('-', '_');
        return text.Length > 0 && (char.IsLetter(text[0]) || text[0] == '_')
            ? text
            : "Value";
    }

    public static string DependencyInjectionTemplate(string ns) => $$"""
    using Mochi.UI.Runtime;

    namespace {{ns}}.Configuration;

    /// <summary>Explicit service registration for the application.</summary>
    public static class DependencyInjection
    {
        public static void Configure()
        {
            // Component.Services.AddSingleton(new ApiService(httpClient));
        }
    }
    """;

    public static string AppSettingsTemplate(string ns) => $$"""
    namespace {{ns}}.Configuration;

    public sealed class AppSettings
    {
        public string ApplicationName { get; init; } = "";
    }
    """;

    public static string ResourceTemplate() =>
        """
        <?xml version="1.0" encoding="utf-8"?>
        <root>
          <resheader name="resmimetype">
            <value>text/microsoft-resx</value>
          </resheader>
          <resheader name="version">
            <value>2.0</value>
          </resheader>
          <resheader name="reader">
            <value>System.Resources.ResXResourceReader, System.Windows.Forms</value>
          </resheader>
          <resheader name="writer">
            <value>System.Resources.ResXResourceWriter, System.Windows.Forms</value>
          </resheader>
        </root>
        """;

    public static string ResourceAccessorTemplate(
        string projectNamespace,
        string resourceNamespace,
        string resourceName,
        string baseName) => $$"""
    using System.Resources;
    using Mochi.UI.Core;

    namespace {{resourceNamespace}};

    /// <summary>Strongly typed access to {{resourceName}}.resx resources.</summary>
    public static class {{resourceName}}
    {
        private static readonly ResourceManager Manager = new(
            "{{baseName}}",
            typeof({{resourceName}}).Assembly);

        public static string Get(string key) =>
            Manager.GetString(key, CultureManager.Current.CurrentCulture) ?? key;
    }
    """;

    public static string BootstrapTemplate(
        string projectName,
        string ns,
        string theme,
        int width,
        int height) => $$"""
    using Mochi.UI.Core;
    using Mochi.UI.Hosting.Avalonia;
    using {{ns}};

    MochiApplication.Create()
        .UseTheme(ThemeMode.{{char.ToUpperInvariant(theme[0])}}{{theme.Substring(1).ToLowerInvariant()}})
        .UseWindow(options =>
        {
            options.Title = "{{projectName}}";
            options.Width = {{width}};
            options.Height = {{height}};
        })
        .Run<MainWindow>();
    """;

    public static string MainWindowTemplate(
        string projectName,
        string ns,
        string title,
        string pageName,
        string tab1,
        bool withNavigation,
        IReadOnlyList<string>? pageNamespaces = null)
    {
        var startPath = RouteRegistry.ToPath(pageName);
        var pageUsings = string.Join("\n",
            (pageNamespaces ?? [$"{ns}.Pages"])
                .Distinct(StringComparer.Ordinal)
                .OrderBy(u => u, StringComparer.Ordinal)
                .Select(u => $"using {u};"));

        return withNavigation
            ? $$"""
                using Mochi.UI.Controls;
                using Mochi.UI.Core;
                using Mochi.UI.Hosting.Avalonia;
                using Mochi.UI.Navigation;
                using Mochi.UI.Runtime;
                {{pageUsings}}
                using static Mochi.UI.Controls.Widgets;

                namespace {{ns}};

                /// <summary>
                /// Application shell — like Flutter's MaterialApp or WPF's MainWindow.
                /// Owns the chrome (app bar, navigation) and hosts pages via the router.
                /// </summary>
                public sealed class MainWindow : Component
                {
                    public MainWindow()
                    {
                        AppRoutes.Register();
                        NavigationService.Start("{{startPath}}");
                        NavigationService.Changed += RequestRebuild;
                    }

                    public override Widget Build() =>
                        Scaffold(
                            topBar: AppBar("{{title}}").WithCenterTitle(),
                            body: NavigationService.BuildCurrent(),
                            bottomBar: NavigationBar(
                                NavigationService.CurrentPath == "/settings" ? 1 : 0,
                                index => NavigationService.GoTo(
                                    index == 0 ? "{{startPath}}" : "/settings"),
                                "{{tab1}}", "Settings"));
                }
                """
            : $$"""
                using Mochi.UI.Controls;
                using Mochi.UI.Core;
                using Mochi.UI.Hosting.Avalonia;
                using Mochi.UI.Navigation;
                using Mochi.UI.Runtime;
                {{pageUsings}}
                using static Mochi.UI.Controls.Widgets;

                namespace {{ns}};

                /// <summary>
                /// Application shell — like Flutter's MaterialApp or WPF's MainWindow.
                /// Owns the chrome (app bar) and hosts pages via the router.
                /// </summary>
                public sealed class MainWindow : Component
                {
                    public MainWindow()
                    {
                        AppRoutes.Register();
                        NavigationService.Start("{{startPath}}");
                        NavigationService.Changed += RequestRebuild;
                    }

                    public override Widget Build() =>
                        Scaffold(
                            topBar: AppBar("{{title}}").WithCenterTitle(),
                            body: NavigationService.BuildCurrent());
                }
                """;
    }

    public static string SettingsPageTemplate(string ns) => $$"""
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Anchor;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}}.Pages;

    public sealed class SettingsPage : Component
    {
        public override Widget Build()
        {
            var notifications = UseState(true);

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Text("Settings", 28).WithWeight(FontWeight.Bold),
                Spacer(16),
                Card(
                    Column(
                        Modifier.Empty.Padding(16),
                        Row(
                            Modifier.Empty.FillMaxWidthOfParent(),
                            Text("Dark mode", 16),
                            Right(Switch(ThemeManager.Current.IsDark, "",
                                value => ThemeManager.Current.Mode =
                                    value ? ThemeMode.Dark : ThemeMode.Light))),
                        Spacer(12),
                        Row(
                            Modifier.Empty.FillMaxWidthOfParent(),
                            Text("Follow system theme", 16),
                            Right(Switch(ThemeManager.Current.Mode == ThemeMode.System, "",
                                value => ThemeManager.Current.Mode =
                                    value ? ThemeMode.System : ThemeManager.Current.IsDark
                                        ? ThemeMode.Dark : ThemeMode.Light))),
                        Spacer(12),
                        Row(
                            Modifier.Empty.FillMaxWidthOfParent(),
                            Text("Notifications", 16),
                            Right(Switch(notifications.Value, "",
                                value => notifications.Value = value))))));
        }
    }
    """;

    public static string ReadmeTemplate(string projectName, string pageName) => $$"""
    # {{projectName}}

    A desktop app built with **[Mochi.UI](https://github.com/ThejavaZ/Mochi.UI)** — a
    declarative, reactive UI framework for .NET. Pure C#, no XAML.

    ## Getting started

    ```bash
    mochi run        # run the app
    mochi dev        # run with hot reload (save a file → rebuild)
    mochi build      # build the project
    ```

    ## Project structure

    ```
    {{projectName}}/
    ├── Program.cs            # bootstrap: theme, window, runs MainWindow
    ├── MainWindow.cs         # app shell (Scaffold: app bar, body, navigation)
    ├── Pages/                # pages — each one a Component with its own state
    │   └── {{pageName}}.cs
    ├── Components/           # reusable pieces → mochi make:component <name>
    ├── ViewModels/           # MVVM view models → mochi make:viewmodel <name>
    ├── Models/               # domain/UI models → mochi make:model <name>
    └── {{projectName}}.csproj
    ```

    ## Core concepts

    ### Component — every screen

    ```csharp
    public sealed class {{pageName}} : Component
    {
        public override Widget Build()
        {
            var count = UseState(0);   // reactive state
            return Column(
                Text($"Count: {count.Value}"),
                Button("Increment", () => count.Value++));
        }
    }
    ```

    Changing a `UseState` value rebuilds the UI automatically.

    ### Scaffold — the shell

    `MainWindow` holds the chrome (app bar, body, navigation) and hosts pages:

    ```csharp
    body: new ComponentView(_{{char.ToLowerInvariant(pageName[0])}}{{pageName.Substring(1)}})
    ```

    `ComponentView` mounts a nested Component, so every page keeps its own
    independent state — just like Flutter's widget composition.

    ## Commands

    | Command | Alias | Description |
    |---------|-------|-------------|
    | `mochi dev` | | Run with hot reload |
    | `mochi run` | | Run once |
    | `mochi make:page <name>` | `mp` | Add a page in `Pages/` |
    | `mochi make:component <name>` | `mco` | Add a reusable component |
    | `mochi make:viewmodel <name>` | `mvm` | Add a ViewModel (MVVM) |
    | `mochi make:model <name>` | `mm` | Add a domain/UI model |

    ## Learn more

    - [Getting started](https://github.com/ThejavaZ/Mochi.UI/blob/main/docs/getting-started/quick-start.md)
    - [Architecture](https://github.com/ThejavaZ/Mochi.UI/blob/main/docs/architecture/overview.md)
    - [All docs](https://github.com/ThejavaZ/Mochi.UI/tree/main/docs)
    """;

    public static string AppPageTemplate(string ns) => $$"""
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}}.Pages;

    public sealed class AppPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Column(
                        Modifier.Empty.Padding(32).Center(),
                        Text("Hello from Mochi!", 24).WithWeight(FontWeight.Bold),
                        Spacer(8),
                        Text("Edit Pages/AppPage.cs to build your app", 14)
                            with { TextColor = ThemeData.Default.MutedText })),
                Spacer(16),
                Button("Click me", () => { }));
    }
    """;

    public static string CounterPageTemplate(string ns) => $$"""
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}}.Pages;

    public sealed class CounterPage : Component
    {
        public override Widget Build()
        {
            var count = UseState(0);

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Column(
                        Modifier.Empty.Padding(40).Center(),
                        Text("CURRENT COUNT", 13)
                            with { TextColor = ThemeData.Default.MutedText },
                        Spacer(8),
                        Text($"{count.Value}", 64).WithWeight(FontWeight.Bold),
                        Spacer(4),
                        Text("Press Increment to count up", 14)
                            with { TextColor = ThemeData.Default.MutedText })),
                Spacer(20),
                Row(
                    Button("Reset", () => count.Value = 0)
                        .WithVariant(ButtonVariant.Secondary),
                    Spacer(12),
                    Button("Increment", () => count.Value++)));
        }
    }
    """;

    public static string LoginPageTemplate(string ns) => $$"""
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}}.Pages;

    public sealed class LoginPage : Component
    {
        public override Widget Build()
        {
            var email = UseState("");
            var password = UseState("");

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Modifier.Empty.Width(360),
                    Column(
                        Modifier.Empty.Padding(24),
                        Text("Welcome back", 24).WithWeight(FontWeight.Bold),
                        Spacer(4),
                        Text("Sign in to continue", 14)
                            with { TextColor = ThemeData.Default.MutedText },
                        Spacer(20),
                        TextField(email.Value, "Email address",
                            value => email.Value = value),
                        Spacer(12),
                        PasswordField(password.Value, "Password",
                            value => password.Value = value),
                        Spacer(20),
                        Button("Sign in", () => { }))),
                Spacer(12),
                Text("Don't have an account? Sign up", 14)
                    with { TextColor = ThemeData.Default.MutedText });
        }
    }
    """;

    public static string LandingPageTemplate(string ns) => $$"""
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}}.Pages;

    public sealed class LandingPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(32).Center(),
                Text("Build beautiful UIs", 40).WithWeight(FontWeight.Bold),
                Spacer(8),
                Text("Declarative · reactive · pure C# — no XAML.", 18)
                    with { TextColor = ThemeData.Default.MutedText },
                Spacer(28),
                Row(
                    Button("Get Started", () => { }),
                    Spacer(12),
                    Button("Documentation", () => { })
                        .WithVariant(ButtonVariant.Secondary)),
                Spacer(36),
                Row(
                    FeatureCard("Declarative",
                        "Describe the UI you want and let Mochi render it."),
                    Spacer(16),
                    FeatureCard("Reactive",
                        "UseState updates your UI automatically."),
                    Spacer(16),
                    FeatureCard("Own layout",
                        "A constraint-based engine, no Avalonia layout.")));

        private static Widget FeatureCard(string title, string description) =>
            Card(
                Modifier.Empty.Width(240),
                Column(
                    Modifier.Empty.Padding(20),
                    Text(title, 18).WithWeight(FontWeight.Bold),
                    Spacer(8),
                    Text(description, 14)
                        with { TextColor = ThemeData.Default.MutedText }));
    }
    """;

    public static string DashboardPageTemplate(string ns) => $$"""
    using Mochi.UI.Controls;
    using Mochi.UI.Core;
    using Mochi.UI.Runtime;
    using static Mochi.UI.Controls.Widgets;

    namespace {{ns}}.Pages;

    public sealed class DashboardPage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Text("Welcome back!", 28).WithWeight(FontWeight.Bold),
                Spacer(4),
                Text("Here's your overview for today", 14)
                    with { TextColor = ThemeData.Default.MutedText },
                Spacer(20),
                Row(
                    StatCard("Revenue", "$12,450", "+12%"),
                    Spacer(12),
                    StatCard("Users", "1,234", "+5%"),
                    Spacer(12),
                    StatCard("Orders", "567", "-2%")),
                Spacer(16),
                Card(
                    Column(
                        Modifier.Empty.Padding(20),
                        Text("Getting started", 18).WithWeight(FontWeight.Bold),
                        Spacer(8),
                        Divider(),
                        Spacer(8),
                        Text("1. Explore the controls in your terminal", 14),
                        Spacer(6),
                        Text("2. Edit Pages/DashboardPage.cs", 14),
                        Spacer(6),
                        Text("3. Add pages with mochi make:page <name>", 14))),
                Spacer(16),
                Row(
                    Button("Get Started", () => { }),
                    Spacer(12),
                    Button("Read the docs", () => { })
                        .WithVariant(ButtonVariant.Secondary)));
    }
    """;
}
