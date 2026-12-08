# Testing Guidelines

How to write tests for Mochi.UI.

## Test Framework

Mochi uses [xUnit](https://xunit.net/) for testing.

## Running Tests

```bash
# Run all tests
dotnet test Mochi.slnx

# Run specific test class
dotnet test --filter "FullyQualifiedName~WidgetTests"

# Run specific test
dotnet test --filter "FullyQualifiedName~Column_preserves_children"
```

## Test Structure

Tests live in `tests/Mochi.UI.Tests/`:

```
tests/Mochi.UI.Tests/
├── WidgetTests.cs      # Widget creation and properties
├── ModifierTests.cs    # Modifier behavior and layout
├── RuntimeTests.cs     # State, lifecycle, reconciliation
├── NavigationTests.cs  # Routes, parameters, guards
├── MvvmTests.cs        # ObservableObject, commands, validation
├── ValidationTests.cs  # Validator rules
├── BindingTests.cs     # One-way and two-way binding
└── GeneratorTests.cs   # Source generator attributes
```

## Writing Tests

### Basic Test

```csharp
[Fact]
public void My_widget_preserves_properties()
{
    var widget = MyWidget("value");

    Assert.Equal("value", widget.Value);
}
```

### Test with State

```csharp
[Fact]
public void State_invalidates_component()
{
    var component = new CounterComponent();
    var invalidations = 0;
    component.Invalidated += () => invalidations++;

    component.Mount();
    component.Rebuild();
    component.Increment();

    Assert.Equal(1, invalidations);
}
```

### Test with Navigation

```csharp
[Fact]
public void Navigation_pushes_and_pops()
{
    var nav = new NavigationController();
    nav.Register(new RouteDefinition("/", () => new Text("Home")));
    nav.Register(new RouteDefinition("/a", () => new Text("A")));
    nav.Start("/");

    nav.Push("/a");

    Assert.Equal("/a", nav.CurrentPath);
    Assert.True(nav.CanGoBack);
    Assert.True(nav.Pop());
    Assert.Equal("/", nav.CurrentPath);
}
```

### Test with Validation

```csharp
[Fact]
public void Validator_detects_required_fields()
{
    var validator = new Validator().Required("Name");
    var target = new { Name = "" };

    var result = validator.Validate(target);

    Assert.False(result.IsValid);
    Assert.NotNull(result.GetError("Name"));
}
```

## Test Naming Convention

Use descriptive names that explain what is being tested:

```csharp
// Good
[Fact]
public void Column_preserves_children_in_declaration_order()

// Bad
[Fact]
public void Test1()
```

## What to Test

### Always Test

- Widget creation and properties
- State changes and invalidation
- Layout calculations
- Navigation routes and parameters
- Validation rules
- Edge cases (empty collections, null values)

### Don't Test

- Framework internals (xUnit, Avalonia)
- Trivial getters/setters
- Visual appearance (use manual testing)
- Performance (use benchmarks)

## Coverage Target

Aim for meaningful coverage of:

- [ ] All public widget types
- [ ] State management
- [ ] Layout engine
- [ ] Navigation
- [ ] MVVM
- [ ] Validation
