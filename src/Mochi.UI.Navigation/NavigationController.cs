using System.Text.Json;
using Mochi.UI.Core;

namespace Mochi.UI.Navigation;

public sealed record RouteContext(
    string Path,
    IReadOnlyDictionary<string, string> Parameters,
    IReadOnlyDictionary<string, string> QueryParameters);

public sealed record NavigationEvent(
    string? From,
    string To,
    NavigationTransition Transition);

public sealed record RouteDefinition(
    string Path,
    Func<RouteContext, Widget> Builder,
    Func<RouteContext, bool>? CanActivate = null,
    NavigationTransition Transition = NavigationTransition.None)
{
    public RouteDefinition(string path, Func<Widget> builder) :
        this(path, _ => builder()) { }

    public RouteDefinition(
        string path,
        Func<Widget> builder,
        Func<RouteContext, bool>? canActivate = null,
        NavigationTransition transition = NavigationTransition.None) :
        this(path, _ => builder(), canActivate, transition) { }
}

public sealed class NavigationController
{
    private readonly Dictionary<string, RouteDefinition> _routes = [];
    private readonly List<string> _history = [];
    private Func<string, Widget>? _notFound;
    private INavigationStackStorage? _storage;

    public event Action? Changed;
    public event Action<string>? NavigationCancelled;
    public event Action<NavigationEvent>? Navigated;
    public event Func<NavigationEvent, CancellationToken, Task<bool>>? BeforeNavigate;
    public event Action<string>? NavigationFailed;
    public event Action<NavigationEvent>? NavigationCompleted;

    public string CurrentPath =>
        _history.Count == 0 ? "/" : _history[^1];

    public bool CanGoBack => _history.Count > 1;

    /// <summary>
    /// Full navigation history as a read-only list.
    /// Index 0 is the root, last index is the current route.
    /// </summary>
    public IReadOnlyList<string> History => _history.AsReadOnly();

    /// <summary>
    /// State objects passed between routes, keyed by route path.
    /// </summary>
    private readonly Dictionary<string, object> _state = [];

    /// <summary>
    /// Passes state to the target route. Read it in the route builder.
    /// </summary>
    public void SetState<T>(string path, T value) where T : notnull =>
        _state[path] = value;

    /// <summary>
    /// Gets state passed to a route. Returns default if not set.
    /// </summary>
    public T? GetState<T>(string path) =>
        _state.TryGetValue(path, out var value) && value is T typed
            ? typed
            : default;

    /// <summary>
    /// Gets state for the current route.
    /// </summary>
    public T? GetCurrentState<T>() =>
        GetState<T>(CurrentPath);

    /// <summary>
    /// Clears state for a route.
    /// </summary>
    public void ClearState(string path) =>
        _state.Remove(path);

    public NavigationTransition CurrentTransition =>
        FindRoute(CurrentPath)?.Route.Transition ??
        NavigationTransition.None;

    public IReadOnlyDictionary<string, string> CurrentParameters =>
        FindRoute(CurrentPath)?.Context.Parameters ??
        new Dictionary<string, string>();

    public IReadOnlyDictionary<string, string> CurrentQueryParameters =>
        FindRoute(CurrentPath)?.Context.QueryParameters ??
        new Dictionary<string, string>();

    public void Register(RouteDefinition route)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route.Path);
        _routes[route.Path] = route;
    }

    public void Group(string prefix, Action<RouteGroupBuilder> configure)
    {
        var group = new RouteGroupBuilder(this, prefix);
        configure(group);
    }

    public void UseNotFound(Func<string, Widget> builder) =>
        _notFound = builder;

    public void UseStorage(INavigationStackStorage storage) =>
        _storage = storage;

    public bool CanRestore =>
        _storage?.Load() is not null;

    public void SaveStack()
    {
        if (_storage is null || _history.Count == 0)
        {
            return;
        }

        var state = new NavigationStackState
        {
            Paths = _history.ToArray(),
            SavedAt = DateTimeOffset.UtcNow
        };
        _storage.Save(JsonSerializer.Serialize(state));
    }

    public bool RestoreStack()
    {
        if (_storage?.Load() is not { } serialized)
        {
            return false;
        }

        var state = JsonSerializer.Deserialize<NavigationStackState>(serialized);
        if (state?.Paths is not { Length: > 0 })
        {
            return false;
        }

        // Validate that all routes still exist before restoring.
        foreach (var path in state.Paths)
        {
            if (FindRoute(path) is null && _notFound is null)
            {
                return false;
            }
        }

        _history.Clear();
        _history.AddRange(state.Paths);
        Changed?.Invoke();
        return true;
    }

    public void ClearSavedStack() =>
        _storage?.Clear();

    /// <summary>
    /// Resolves a deep link argument to a valid route path.
    /// Returns null if the path is not registered.
    /// </summary>
    public string? ResolveDeepLink(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        // Accept both "/route" and "route" formats.
        var normalized = path.StartsWith('/')
            ? path
            : $"/{path}";

        return FindRoute(normalized) is not null
            ? normalized
            : null;
    }

    public bool Start(string path)
    {
        if (!TryResolve(path, out var match))
        {
            EnsureRoute(path);
            return false;
        }

        if (!CanActivate(match))
        {
            return false;
        }

        var navigationEvent = new NavigationEvent(
            null,
            path,
            match.Route.Transition);

        if (!RunBeforeNavigate(navigationEvent))
        {
            return false;
        }

        _history.Clear();
        _history.Add(path);
        Changed?.Invoke();
        Navigated?.Invoke(navigationEvent);
        NavigationCompleted?.Invoke(navigationEvent);
        return true;
    }

    public bool Push(string path)
    {
        if (!TryResolve(path, out var match))
        {
            EnsureRoute(path);
            return false;
        }

        if (!CanActivate(match))
        {
            return false;
        }

        var navigationEvent = new NavigationEvent(
            _history.Count > 0 ? _history[^1] : null,
            path,
            match.Route.Transition);

        if (!RunBeforeNavigate(navigationEvent))
        {
            return false;
        }

        _history.Add(path);
        Changed?.Invoke();
        Navigated?.Invoke(navigationEvent);
        NavigationCompleted?.Invoke(navigationEvent);
        return true;
    }

    public bool Replace(string path)
    {
        if (!TryResolve(path, out var match))
        {
            EnsureRoute(path);
            return false;
        }

        if (!CanActivate(match))
        {
            return false;
        }

        var previous = _history.Count > 1 ? _history[^2] : null;
        var navigationEvent = new NavigationEvent(
            previous,
            path,
            match.Route.Transition);

        if (!RunBeforeNavigate(navigationEvent))
        {
            return false;
        }

        if (_history.Count == 0)
        {
            _history.Add(path);
        }
        else
        {
            _history[^1] = path;
        }

        Changed?.Invoke();
        Navigated?.Invoke(navigationEvent);
        NavigationCompleted?.Invoke(navigationEvent);
        return true;
    }

    public bool Pop()
    {
        if (!CanGoBack)
        {
            return false;
        }

        var previous = CurrentPath;
        _history.RemoveAt(_history.Count - 1);
        Changed?.Invoke();
        var navigationEvent = new NavigationEvent(
            previous,
            CurrentPath,
            CurrentTransition);
        Navigated?.Invoke(navigationEvent);
        NavigationCompleted?.Invoke(navigationEvent);
        return true;
    }

    public Widget BuildCurrent() =>
        FindRoute(CurrentPath) is { } match
            ? match.Route.Builder(match.Context)
            : _notFound?.Invoke(CurrentPath) ??
              throw new InvalidOperationException(
                  $"No route registered for '{CurrentPath}'.");

    private void EnsureRoute(string path)
    {
        if (FindRoute(path) is null && _notFound is null)
        {
            throw new InvalidOperationException(
                $"No route registered for '{path}'.");
        }
    }

    private bool TryResolve(string path, out RouteMatch match)
    {
        match = FindRoute(path)!;
        return match is not null;
    }

    private bool CanActivate(RouteMatch match)
    {
        if (match.Route.CanActivate is null ||
            match.Route.CanActivate(match.Context))
        {
            return true;
        }

        NavigationCancelled?.Invoke(match.Context.Path);
        return false;
    }

    private bool RunBeforeNavigate(NavigationEvent navigationEvent)
    {
        if (BeforeNavigate is null)
        {
            return true;
        }

        try
        {
            var task = BeforeNavigate.Invoke(
                navigationEvent,
                CancellationToken.None);
            task.Wait();
            return task.Result;
        }
        catch (AggregateException exception)
        {
            var inner = exception.InnerException;
            NavigationFailed?.Invoke(inner?.Message ?? exception.Message);
            return false;
        }
        catch (Exception exception)
        {
            NavigationFailed?.Invoke(exception.Message);
            return false;
        }
    }

    private RouteMatch? FindRoute(string path)
    {
        var pathParts = path.Split('?', 2);
        var routePath = pathParts[0];
        var queryParameters = ParseQuery(
            pathParts.Length > 1 ? pathParts[1] : string.Empty);

        foreach (var route in _routes.Values)
        {
            var pattern = route.Path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var actual = routePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (pattern.Length != actual.Length)
            {
                continue;
            }

            var parameters = new Dictionary<string, string>();
            var matches = true;
            for (var index = 0; index < pattern.Length; index++)
            {
                if (pattern[index].StartsWith('{') &&
                    pattern[index].EndsWith('}'))
                {
                    parameters[pattern[index][1..^1]] = actual[index];
                }
                else if (!string.Equals(pattern[index], actual[index], StringComparison.OrdinalIgnoreCase))
                {
                    matches = false;
                    break;
                }
            }

            if (matches)
            {
                return new RouteMatch(
                    route,
                    new RouteContext(path, parameters, queryParameters));
            }
        }

        return null;
    }

    private static IReadOnlyDictionary<string, string> ParseQuery(string query)
    {
        var result = new Dictionary<string, string>();
        foreach (var pair in query.Split(
                     '&',
                     StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            result[Uri.UnescapeDataString(parts[0])] =
                parts.Length > 1
                    ? Uri.UnescapeDataString(parts[1])
                    : string.Empty;
        }

        return result;
    }

    private sealed record RouteMatch(
        RouteDefinition Route,
        RouteContext Context);

    public sealed class RouteGroupBuilder
    {
        private readonly NavigationController _controller;
        private readonly string _prefix;

        internal RouteGroupBuilder(
            NavigationController controller,
            string prefix)
        {
            _controller = controller;
            _prefix = prefix.TrimEnd('/');
        }

        public void Map(string path, Func<Widget> builder) =>
            _controller.Register(new RouteDefinition(Combine(path), builder));

        public void Map(
            string path,
            Func<Widget> builder,
            NavigationTransition transition) =>
            _controller.Register(new RouteDefinition(
                Combine(path),
                builder,
                null,
                transition));

        public void Map(
            string path,
            Func<RouteContext, Widget> builder) =>
            _controller.Register(new RouteDefinition(Combine(path), builder));

        public void Map(
            string path,
            Func<RouteContext, Widget> builder,
            NavigationTransition transition) =>
            _controller.Register(new RouteDefinition(
                Combine(path),
                builder,
                null,
                transition));

        public void Group(
            string prefix,
            Action<RouteGroupBuilder> configure)
        {
            var nested = new RouteGroupBuilder(
                _controller,
                Combine(prefix));
            configure(nested);
        }

        private string Combine(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || path == "/")
            {
                return string.IsNullOrEmpty(_prefix) ? "/" : _prefix;
            }

            return $"{_prefix}/{path.Trim('/')}";
        }
    }
}

public sealed record NavigationStackState
{
    public string[] Paths { get; init; } = [];
    public DateTimeOffset SavedAt { get; init; }
}
