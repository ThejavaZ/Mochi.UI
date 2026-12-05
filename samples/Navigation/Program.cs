using Laranet.Http;
using Microsoft.Extensions.DependencyInjection;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Navigation;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

var services = new ServiceCollection();
services.AddLaranetHttp(options =>
{
    options.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
    options.Timeout = TimeSpan.FromSeconds(15);
});

PokemonApi.Client = services
    .BuildServiceProvider()
    .GetRequiredService<LaranetHttp>();

var deepLink = args.Length > 0 ? args[0] : null;

DeepLink.InitialRoute = deepLink;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options => options.Title = "Mochi Navigation")
    .Run<NavigationApp>();

public static class DeepLink
{
    public static string? InitialRoute { get; set; }
}

public static class PokemonApi
{
    public static LaranetHttp Client { get; set; } = null!;
}

public sealed record PokemonResponse(string Name, int Id);

public sealed class NavigationApp : Component
{
    private readonly NavigationController _navigation = new();
    private bool _loading;
    private string? _pokemonName;
    private string? _pokemonError;
    private PokemonResponse? _pokemon;

    public NavigationApp()
    {
        _navigation.Register(new RouteDefinition("/", Home));
        _navigation.Register(new RouteDefinition(
            "/pokemon/{name}",
            (Func<RouteContext, Widget>)(context => Pokemon(context)),
            null,
            NavigationTransition.Fade));
        _navigation.Group("/dashboard", dashboard =>
        {
            dashboard.Map("", Dashboard, NavigationTransition.Slide);
            dashboard.Map("/settings", Settings, NavigationTransition.Fade);
            dashboard.Group("/account", account =>
            {
                account.Map("/profile/{id}", Profile, NavigationTransition.Slide);
            });
        });
        _navigation.UseNotFound(path => Text($"404 - Route not found: {path}"));
        _navigation.UseStorage(
            new FileNavigationStackStorage(
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.ApplicationData),
                    "mochi-navigation",
                    "stack.json")));
        _navigation.Changed += RequestRebuild;
        _navigation.BeforeNavigate += async (navigationEvent, cancellationToken) =>
        {
            if (navigationEvent.To == "/settings")
            {
                await Task.Delay(300, cancellationToken);
            }
            return true;
        };
        _navigation.NavigationFailed += error =>
            Console.WriteLine($"Navigation failed: {error}");

        if (_navigation.CanRestore && _navigation.RestoreStack())
        {
            Console.WriteLine($"Restored navigation to {_navigation.CurrentPath}");
        }
        else if (DeepLink.InitialRoute is not null &&
                 _navigation.Push(DeepLink.InitialRoute))
        {
            Console.WriteLine($"Opened deep link: {DeepLink.InitialRoute}");
        }
        else
        {
            _navigation.Start("/");
        }
    }

    public override Widget Build() =>
        AnimatedContent(
            _navigation.BuildCurrent(),
            _navigation.CurrentTransition);

    private Widget Home() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Mochi Navigation", 28),
            Text("Routes, query parameters and a typed HTTP request.", 16),
            Button("Load Pikachu", () => LoadPokemon("pikachu")),
            Button("Dashboard", () => _navigation.Push("/dashboard")));

    private Widget Dashboard() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Dashboard", 28),
            Button("Settings", () => _navigation.Push("/dashboard/settings")),
            Button("Profile", () => _navigation.Push("/dashboard/account/profile/42")),
            Button("Back", () => _navigation.Pop()));

    private Widget Pokemon(RouteContext context)
    {
        if (_loading)
        {
            return Column(
                Modifier.Empty.Padding(24),
                Text($"Loading {context.Parameters["name"]}..."),
                Button("Back", () => _navigation.Pop()));
        }

        if (_pokemonError is not null)
        {
            return Column(
                Modifier.Empty.Padding(24),
                Text("Request failed"),
                Text(_pokemonError, 16),
                Button("Back", () => _navigation.Pop()));
        }

        return Column(
            Modifier.Empty.Padding(24),
            Text($"Pokemon: {_pokemon?.Name ?? context.Parameters["name"]}", 28),
            Text($"Id: {_pokemon?.Id}", 16),
            Button("Back", () => _navigation.Pop()));
    }

    private Widget Settings() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Settings", 28),
            Button("Back", () => _navigation.Pop()));

    private Widget Profile(RouteContext context) =>
        Column(
            Modifier.Empty.Padding(24),
            Text($"Profile: {context.Parameters["id"]}", 28),
            Button("Back", () => _navigation.Pop()));

    private async void LoadPokemon(string name)
    {
        _pokemonName = name;
        _pokemon = null;
        _pokemonError = null;
        _loading = true;
        _navigation.Push($"/pokemon/{name}?source=home");

        try
        {
            var result = await PokemonApi.Client.GetAsync<PokemonResponse>(
                $"pokemon/{name}");
            _pokemon = result.IsSuccess
                ? result.Value
                : null;
            _pokemonError = result.IsSuccess
                ? null
                : result.Error ?? "Unknown HTTP error";
        }
        catch (Exception exception)
        {
            _pokemonError = exception.Message;
        }
        finally
        {
            _loading = false;
            RequestRebuild();
        }
    }
}
