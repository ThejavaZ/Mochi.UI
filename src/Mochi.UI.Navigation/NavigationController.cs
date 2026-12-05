using Mochi.UI.Core;

namespace Mochi.UI.Navigation;

public sealed record RouteDefinition(
    string Path,
    Func<Widget> Builder);

public sealed class NavigationController
{
    private readonly Dictionary<string, RouteDefinition> _routes = [];
    private readonly List<string> _history = [];

    public event Action? Changed;

    public string CurrentPath =>
        _history.Count == 0 ? "/" : _history[^1];

    public bool CanGoBack => _history.Count > 1;

    public void Register(RouteDefinition route)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route.Path);
        _routes[route.Path] = route;
    }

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
        _routes.TryGetValue(CurrentPath, out var route)
            ? route.Builder()
            : throw new InvalidOperationException(
                $"No route registered for '{CurrentPath}'.");

    private void EnsureRoute(string path)
    {
        if (!_routes.ContainsKey(path))
        {
            throw new InvalidOperationException(
                $"No route registered for '{path}'.");
        }
    }
}
