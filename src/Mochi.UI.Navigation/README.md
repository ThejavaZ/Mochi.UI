# Mochi.UI.Navigation

Routes, navigation stack, and transitions for Mochi UI.

This package provides a complete navigation system: routes with parameters, stack navigation, guards, transitions, persistence, and deep links.

## Installation

```bash
dotnet add package Mochi.UI.Navigation
```

## Quick Start

```csharp
using Mochi.UI.Navigation;

var nav = new NavigationController();

// Register routes
nav.Register(new RouteDefinition("/", () => HomePage()));
nav.Register(new RouteDefinition("/details/{id}", context =>
    DetailsPage(context.Parameters["id"])));

// Navigate
nav.Start("/");
nav.Push("/details/42");
nav.Pop();
```

## Routes

### Basic Routes

```csharp
nav.Register(new RouteDefinition("/", () => HomePage()));
nav.Register(new RouteDefinition("/about", () => AboutPage()));
```

### Route Parameters

```csharp
nav.Register(new RouteDefinition(
    "/profile/{id}",
    context => ProfilePage(context.Parameters["id"])));

nav.Push("/profile/42");
// context.Parameters["id"] == "42"
```

### Query Parameters

```csharp
nav.Register(new RouteDefinition(
    "/search",
    context => SearchPage(context.QueryParameters["query"])));

nav.Push("/search?query=mochi&page=2");
// context.QueryParameters["query"] == "mochi"
```

### Nested Routes

```csharp
nav.Group("/dashboard", dashboard =>
{
    dashboard.Map("", DashboardHome);
    dashboard.Map("/settings", DashboardSettings);
    dashboard.Group("/account", account =>
    {
        account.Map("/profile/{id}", ProfilePage);
    });
});
```

## Navigation

### Push / Pop / Replace

```csharp
nav.Push("/details");     // Add to stack
nav.Pop();                // Remove from stack
nav.Replace("/new-route"); // Replace current route
```

### State Passing

```csharp
nav.SetState("/details", selectedUser);
nav.Push("/details");

// In the route builder:
var user = nav.GetCurrentState<User>();
```

### History Inspection

```csharp
foreach (var path in nav.History)
{
    Console.WriteLine(path);
}
// "/", "/a", "/b"
```

## Route Guards

Block navigation until a condition is met:

```csharp
nav.Register(new RouteDefinition(
    "/admin",
    AdminPage,
    canActivate: _ => isAuthenticated));

nav.NavigationCancelled += path =>
{
    Console.WriteLine($"Access denied to {path}");
};
```

## Transitions

Configure transitions per route:

```csharp
nav.Register(new RouteDefinition(
    "/details",
    DetailsPage,
    transition: NavigationTransition.Fade));

nav.Register(new RouteDefinition(
    "/settings",
    SettingsPage,
    transition: NavigationTransition.Slide));
```

Available: `None`, `Fade`, `Slide`, `Scale`

## Events

```csharp
// Before navigation (can cancel)
nav.BeforeNavigate += async (navEvent, ct) =>
{
    if (navEvent.To == "/settings")
    {
        await Task.Delay(300, ct);
    }
    return true; // false cancels navigation
};

// After navigation
nav.Navigated += navEvent =>
{
    Console.WriteLine($"From {navEvent.From} to {navEvent.To}");
};

// After transition completes
nav.NavigationCompleted += navEvent =>
{
    Console.WriteLine($"Arrived at {navEvent.To}");
};

// Navigation failed
nav.NavigationFailed += error =>
{
    Console.WriteLine($"Error: {error}");
};
```

## Persistence

Save and restore the navigation stack:

```csharp
nav.UseStorage(new FileNavigationStackStorage("nav-state.json"));

// On close
nav.SaveStack();

// On open
if (nav.CanRestore && nav.RestoreStack())
{
    // Restored
}
else
{
    nav.Start("/");
}
```

## Deep Links

Resolve command-line arguments to routes:

```csharp
var route = nav.ResolveDeepLink("/dashboard");
// Returns "/dashboard" or null

nav.Start("/");
if (route is not null)
{
    nav.Push(route);
}
```

## Key Types

| Type | Description |
|------|-------------|
| `NavigationController` | Main navigation manager |
| `RouteDefinition` | Route configuration |
| `RouteContext` | Route parameters and query |
| `NavigationEvent` | Navigation event data |
| `NavigationTransition` | Transition style |
| `NavigationStackStorage` | Persistence interface |

## Dependencies

- `Mochi.UI.Core`
