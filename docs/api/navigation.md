# Navigation API

## NavigationController

Main navigation manager.

```csharp
public sealed class NavigationController
{
    // Properties
    public string CurrentPath { get; }
    public bool CanGoBack { get; }
    public IReadOnlyList<string> History { get; }
    public NavigationTransition CurrentTransition { get; }
    public IReadOnlyDictionary<string, string> CurrentParameters { get; }
    public IReadOnlyDictionary<string, string> CurrentQueryParameters { get; }
    public bool CanRestore { get; }

    // Route registration
    public void Register(RouteDefinition route);
    public void Group(string prefix, Action<RouteGroupBuilder> configure);
    public void UseNotFound(Func<string, Widget> builder);
    public void UseStorage(INavigationStackStorage storage);

    // Navigation
    public bool Start(string path);
    public bool Push(string path);
    public bool Replace(string path);
    public bool Pop();

    // State
    public void SetState<T>(string path, T value) where T : notnull;
    public T? GetState<T>(string path);
    public T? GetCurrentState<T>();
    public void ClearState(string path);

    // Persistence
    public void SaveStack();
    public bool RestoreStack();
    public void ClearSavedStack();

    // Deep links
    public string? ResolveDeepLink(string path);

    // Events
    public event Action? Changed;
    public event Action<string>? NavigationCancelled;
    public event Action<NavigationEvent>? Navigated;
    public event Action<NavigationEvent>? NavigationCompleted;
    public event Func<NavigationEvent, CancellationToken, Task<bool>>? BeforeNavigate;
    public event Action<string>? NavigationFailed;
}
```

## RouteDefinition

```csharp
public sealed record RouteDefinition(
    string Path,
    Func<RouteContext, Widget> Builder,
    Func<RouteContext, bool>? CanActivate = null,
    NavigationTransition Transition = NavigationTransition.None);
```

## RouteContext

```csharp
public sealed record RouteContext(
    string Path,
    IReadOnlyDictionary<string, string> Parameters,
    IReadOnlyDictionary<string, string> QueryParameters);
```

## NavigationEvent

```csharp
public sealed record NavigationEvent(
    string? From,
    string To,
    NavigationTransition Transition);
```

## NavigationTransition

```csharp
public enum NavigationTransition
{
    None,
    Fade,
    Slide,
    Scale
}
```

## Storage

```csharp
public interface INavigationStackStorage
{
    void Save(string serializedStack);
    string? Load();
    void Clear();
}

public sealed class FileNavigationStackStorage : INavigationStackStorage;
public sealed class MemoryNavigationStackStorage : INavigationStackStorage;
```
