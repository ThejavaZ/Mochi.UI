# Code Standards

Coding conventions for Mochi.UI.

## Naming

### PascalCase

- Public types: `Widget`, `Component`, `Button`
- Public methods: `Build()`, `UseState()`
- Public properties: `Value`, `IsMounted`
- Enums: `ButtonVariant`, `FontWeight`

### camelCase

- Local variables: `count`, `items`
- Parameters: `value`, `onClick`
- Private fields: `_name`, `_email`

### Underscore prefix

- Private fields: `_state`, `_renderer`

## Documentation

### XML Comments

All public APIs must have XML documentation:

```csharp
/// <summary>
/// A clickable button with configurable variant and states.
/// </summary>
/// <param name="Label">The button text.</param>
/// <param name="OnClick">Callback when clicked.</param>
/// <example>
/// <code>
/// Button("Save", OnClick)
/// </code>
/// </example>
public sealed record Button(string Label, Action OnClick) : Widget;
```

### README Files

Each project must have a `README.md` explaining:

- What it does
- Installation
- Usage examples
- Key types

## Code Style

### Use `var` when obvious

```csharp
// Good
var count = 0;
var items = new List<string>();

// Bad
int count = 0;
List<string> items = new List<string>();
```

### Prefer records for immutable types

```csharp
// Good
public sealed record Text(string Value) : Widget;

// Bad
public class Text : Widget { public string Value { get; } }
```

### Keep methods small

```csharp
// Good — focused
private void UpdateText(TextBlock block, Text text)
{
    block.Text = text.Value;
    block.FontSize = text.FontSize;
}

// Bad — too many responsibilities
private void UpdateEverything(Control control, Widget widget) { /* ... */ }
```

### Use expression bodies when possible

```csharp
// Good
public override Widget Build() => Text("Hello");

// OK (multi-line)
public override Widget Build()
{
    var count = UseState(0);
    return Text($"Count: {count.Value}");
}
```

## Architecture Rules

1. **Core has no dependencies** — `Mochi.UI.Core` must not reference Avalonia
2. **Avalonia is isolated** — Only `Mochi.UI.Hosting.Avalonia` references Avalonia
3. **Widgets are immutable** — Use `with` expressions, not setters
4. **State is local** — `UseState` lives in `Build()`
5. **Tests for everything** — New features require tests

## Git Conventions

### Commit Messages

```
feat: add new widget
fix: correct layout calculation
docs: update API reference
test: add navigation tests
refactor: extract shared logic
style: improve formatting
chore: update dependencies
```

### Branch Names

```
feature/widget-name
fix/issue-description
docs/documentation-update
```

## File Organization

### One widget per logical group

```csharp
// Widgets.cs — all widget records
// Widgets — all factory methods
```

### Separate concerns

```text
Core/       → Types only
Runtime/    → Behavior only
Controls/   → Widget definitions only
Layout/     → Layout calculations only
```
