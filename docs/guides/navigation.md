# Navigation

Mochi provides a complete navigation system with routes, parameters, guards, and transitions.

## Basic Navigation

Generated projects use `Routes.cs` and `NavigationService`:

```csharp
NavigationService.Register<HomePage>("/home");
NavigationService.Start("/home");
NavigationService.GoTo<SettingsPage>();
NavigationService.GoBack();
```

`mochi make:page Settings` appends the route registration automatically.

### Register Routes

```csharp
var nav = new NavigationController();

nav.Register(new RouteDefinition("/", () => HomePage()));
nav.Register(new RouteDefinition("/about", () => AboutPage()));
nav.Register(new RouteDefinition("/settings", () => SettingsPage()));
```

### Navigate

```csharp
nav.Start("/");           // Initial route
nav.Push("/about");       // Go forward
nav.Pop();                // Go back
nav.Replace("/settings"); // Replace current
```

### Build Current Page

```csharp
public override Widget Build() => nav.BuildCurrent();
```

## Route Parameters

### Dynamic Segments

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
    context => SearchPage(
        context.QueryParameters["query"],
        context.QueryParameters["page"])));

nav.Push("/search?query=mochi&page=2");
// context.QueryParameters["query"] == "mochi"
// context.QueryParameters["page"] == "2"
```

## Nested Routes

Organize routes hierarchically:

```csharp
nav.Group("/dashboard", dashboard =>
{
    dashboard.Map("", DashboardHome);
    dashboard.Map("/settings", DashboardSettings);
    dashboard.Map("/reports", DashboardReports);

    dashboard.Group("/account", account =>
    {
        account.Map("", AccountHome);
        account.Map("/profile/{id}", ProfilePage);
        account.Map("/security", SecurityPage);
    });
});
```

This creates routes like:

```text
/dashboard
/dashboard/settings
/dashboard/reports
/dashboard/account
/dashboard/account/profile/42
/dashboard/account/security
```

## Route Guards

Block navigation until a condition is met:

```csharp
nav.Register(new RouteDefinition(
    "/admin",
    AdminPage,
    canActivate: _ => isAuthenticated));

// Handle blocked navigation
nav.NavigationCancelled += path =>
{
    Console.WriteLine($"Access denied to {path}");
};
```

## Transitions

### Configure per Route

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

### Available Transitions

```csharp
NavigationTransition.None    // No animation
NavigationTransition.Fade    // Fade in
NavigationTransition.Slide   // Slide from right
NavigationTransition.Scale   // Scale up
```

### Use AnimatedContent

```csharp
public override Widget Build() =>
    AnimatedContent(
        nav.BuildCurrent(),
        nav.CurrentTransition);
```

## Events

### BeforeNavigate

Intercept navigation before it happens:

```csharp
nav.BeforeNavigate += async (navEvent, cancellationToken) =>
{
    if (navEvent.To == "/settings")
    {
        await Task.Delay(300, cancellationToken);
    }
    return true;  // false cancels navigation
};
```

### Navigated

After navigation completes:

```csharp
nav.Navigated += navEvent =>
{
    Console.WriteLine($"From {navEvent.From} to {navEvent.To}");
};
```

### NavigationCompleted

After transition animation completes:

```csharp
nav.NavigationCompleted += navEvent =>
{
    Console.WriteLine($"Arrived at {navEvent.To}");
};
```

### NavigationFailed

When navigation fails:

```csharp
nav.NavigationFailed += error =>
{
    Console.WriteLine($"Error: {error}");
};
```

## State Passing

Pass objects between routes:

```csharp
// Before navigating
nav.SetState("/details", selectedUser);
nav.Push("/details");

// In the route builder
nav.Register(new RouteDefinition(
    "/details",
    _ =>
    {
        var user = nav.GetCurrentState<User>();
        return DetailsPage(user);
    }));
```

## Persistence

Save and restore navigation stack:

```csharp
nav.UseStorage(
    new FileNavigationStackStorage(
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "myapp",
            "nav-state.json")));

// On close
nav.SaveStack();

// On open
if (nav.CanRestore && nav.RestoreStack())
{
    // Restored previous state
}
else
{
    nav.Start("/");
}
```

## Deep Links

Resolve command-line arguments:

```csharp
var route = nav.ResolveDeepLink(args[0]);
nav.Start("/");
if (route is not null)
{
    nav.Push(route);
}
```

## Complete Example

```csharp
public sealed class AppShell : Component
{
    private readonly NavigationController _nav = new();

    public AppShell()
    {
        _nav.Register(new RouteDefinition("/", HomePage));
        _nav.Register(new RouteDefinition(
            "/profile/{id}",
            context => ProfilePage(context.Parameters["id"])));
        _nav.Register(new RouteDefinition(
            "/settings",
            SettingsPage,
            transition: NavigationTransition.Slide));
        _nav.UseNotFound(path => Text($"404: {path}"));
        _nav.Changed += RequestRebuild;
        _nav.Start("/");
    }

    public override Widget Build() =>
        AnimatedContent(
            _nav.BuildCurrent(),
            _nav.CurrentTransition);
}
```
