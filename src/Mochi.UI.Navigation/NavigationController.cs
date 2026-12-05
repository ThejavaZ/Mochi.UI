using Mochi.UI.Core;

namespace Mochi.UI.Navigation;

public sealed record RouteContext(
    string Path,
    IReadOnlyDictionary<string, string> Parameters);

public sealed record RouteDefinition(
    string Path,
    Func<RouteContext, Widget> Builder)
{
    public RouteDefinition(string path, Func<Widget> builder) :
        this(path, _ => builder()) { }
}

public sealed class NavigationController
{
    private readonly Dictionary<string, RouteDefinition> _routes = [];
    private readonly List<string> _history = [];
    private Func<string, Widget>? _notFound;

    public event Action? Changed;

    public string CurrentPath =>
        _history.Count == 0 ? "/" : _history[^1];

    public bool CanGoBack => _history.Count > 1;

    public IReadOnlyDictionary<string, string> CurrentParameters =>
        FindRoute(CurrentPath)?.Context.Parameters ??
        new Dictionary<string, string>();

    public void Register(RouteDefinition route)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route.Path);
        _routes[route.Path] = route;
    }

    public void UseNotFound(Func<string, Widget> builder) =>
        _notFound = builder;

    public void Start(string path)
    {
        EnsureRoute(path);
        _history.Clear();
        _history.Add(path);
        Changed?.Invoke();
    }

    public void Push(string path)
    {
        EnsureRoute(path);
        _history.Add(path);
        Changed?.Invoke();
    }

    public void Replace(string path)
    {
        EnsureRoute(path);
        if (_history.Count == 0)
        {
            _history.Add(path);
        }
        else
        {
            _history[^1] = path;
        }

        Changed?.Invoke();
    }

    public bool Pop()
    {
        if (!CanGoBack)
        {
            return false;
        }

        _history.RemoveAt(_history.Count - 1);
        Changed?.Invoke();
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

    private RouteMatch? FindRoute(string path)
    {
        foreach (var route in _routes.Values)
        {
            var pattern = route.Path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var actual = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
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
                    new RouteContext(path, parameters));
            }
        }

        return null;
    }

    private sealed record RouteMatch(
        RouteDefinition Route,
        RouteContext Context);
}
