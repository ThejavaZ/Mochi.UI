# Mochi.UI API Reference

Complete reference for all Mochi.UI APIs.

## Core Types

### Widget

Base type for all UI descriptions.

```csharp
public abstract record Widget
{
    public Modifier Layout { get; init; }
    public string? Key { get; init; }
    public Widget WithKey(string key);
    public Widget WithLayout(Modifier modifier);
    public virtual IReadOnlyList<Widget> GetChildren() => [];
}
```

### Component

Base type for reusable UI components with state.

```csharp
public abstract class Component
{
    public event Action? Invalidated;
    public bool IsMounted { get; }

    public abstract Widget Build();

    protected State<T> UseState<T>(T initialValue);
    protected void RequestRebuild();

    public void Mount();
    public void Unmount();
}
```

### State

Reactive state container.

```csharp
public sealed class State<T>
{
    public T Value { get; set; }
}
```

## Modifiers

### Layout

```csharp
Modifier.Empty
    .FillMaxSize()              // Fill parent in both dimensions
    .FillMaxWidthOfParent()     // Fill parent width
    .FillMaxHeightOfParent()    // Fill parent height
    .Padding(24)                // Uniform padding
    .Padding(16, 8)             // Horizontal, vertical padding
    .Width(200)                 // Fixed width
    .Height(100)                // Fixed height
    .MinWidth(100)              // Minimum width
    .MaxWidth(400)              // Maximum width
    .MinHeight(50)              // Minimum height
    .MaxHeight(300)             // Maximum height
    .Center()                   // Center in both axes
    .Expanded()                 // Take remaining space (weight 1)
    .Flexible(2)                // Take remaining space (weight 2)
```

### Alignment

```csharp
Modifier.Empty.Align(
    MainAxisAlignment.Center,    // Start, Center, End, SpaceBetween, SpaceAround, SpaceEvenly
    CrossAxisAlignment.Center    // Start, Center, End, Stretch
)
```

## Layout Widgets

### Column

Vertical stack.

```csharp
Column(child1, child2, child3)
Column(Modifier.Empty.Padding(24), child1, child2)
```

### Row

Horizontal stack.

```csharp
Row(child1, child2, child3)
Row(Modifier.Empty.Padding(24), child1, child2)
```

### Box / Stack

Overlay positioning.

```csharp
Box(child1, child2)
Stack(child1, child2)
```

### Spacer

Empty space.

```csharp
Spacer(16)      // 16px horizontal
Spacer(0, 24)   // 24px vertical
```

## Content Widgets

### Text

```csharp
Text("Hello World")
Text("Hello", fontSize: 28)
```

### Image

```csharp
Image("avatar.png")
Image("logo.png", width: 120, height: 80)
```

### Icon

```csharp
Icon(IconKind.Settings)
Icon(IconKind.Add, size: 32)
```

## Form Controls

### TextField

```csharp
TextField(value, "Placeholder", onChanged)
TextField(value, "Placeholder", onChanged, isPassword: true)
```

### PasswordField

```csharp
PasswordField(value, "Password", onChanged)
PasswordField(value, "Password", onChanged, showRevealButton: true)
```

### Checkbox

```csharp
Checkbox(isChecked, "Label", onChanged)
```

### Switch

```csharp
Switch(isOn, "Label", onChanged)
```

### RadioButton

```csharp
RadioButton(isSelected, "Label", group, onChanged)
```

### Slider

```csharp
Slider(value, minimum, maximum, onChanged)
```

### Select

```csharp
Select(selectedIndex, onChanged, "Option 1", "Option 2")
```

### DatePicker

```csharp
DatePicker(selectedDate, onChanged)
```

### TimePicker

```csharp
TimePicker(selectedTime, onChanged)
```

### Calendar

```csharp
Calendar(selectedDate, onChanged)
```

## Feedback Widgets

### Button

```csharp
Button("Click me", onClick)
Button(Modifier.Empty.Width(200), "Click me", onClick)
```

### IconButton

```csharp
IconButton(IconKind.Add, onClick)
```

### ProgressBar

```csharp
ProgressBar(value, maximum)
ProgressBar(value, maximum, isIndeterminate: true)
```

### ProgressRing

```csharp
ProgressRing(isActive: true, size: 32)
```

## Surface Widgets

### Card

```csharp
Card(child1, child2)
Card(Modifier.Empty.Padding(16), child1, child2)
```

### Divider

```csharp
Divider()
Divider(thickness: 2)
```

## Navigation Widgets

### Scaffold

```csharp
Scaffold(
    appBar: AppBar("Title"),
    body: Content(),
    floatingActionButton: FloatingActionButton("＋", onClick),
    bottomBar: NavigationBar(...),
    drawer: Drawer(isOpen, onClose, children),
    dialog: Dialog(isOpen, title, onClose, children),
    snackbar: Snackbar("Message", isVisible),
    bottomSheet: BottomSheet(isOpen, onClose, children));
```

### AppBar

```csharp
AppBar("Page Title")
```

### FloatingActionButton

```csharp
FloatingActionButton("＋", onClick)
```

### NavigationBar / NavigationRail

```csharp
NavigationBar(selectedIndex, onChanged, "Home", "Settings")
NavigationRail(selectedIndex, onChanged, "Home", "Settings")
```

### AdaptiveNavigation

```csharp
AdaptiveNavigation(selectedIndex, breakpoint, onChanged, "Home", "Settings")
```

### Drawer

```csharp
Drawer(isOpen, onClose, child1, child2)
```

### Dialog

```csharp
Dialog(isOpen, title, onClose, child1, child2)
```

### Snackbar

```csharp
Snackbar("Changes saved", isVisible)
```

### BottomSheet

```csharp
BottomSheet(isOpen, onClose, child1, child2)
```

### Tooltip

```csharp
Tooltip("Help text", targetWidget)
```

## Animation Widgets

### AnimatedContent

```csharp
AnimatedContent(child, NavigationTransition.Fade)
```

Transitions: `None`, `Fade`, `Slide`, `Scale`

## MVVM

### ObservableObject

```csharp
public abstract class ObservableObject : INotifyPropertyChanged
{
    protected bool SetProperty<T>(ref T field, T value, string? propertyName = null);
    protected void OnPropertyChanged(string? propertyName = null);
}
```

### ViewModel

```csharp
public abstract class ViewModel : ObservableObject
{
    public bool IsBusy { get; protected set; }
    public string? ErrorMessage { get; protected set; }
    public ValidationResult ValidationResult { get; }
    public bool IsValid { get; }

    protected Validator? Validator { get; }
    protected bool Validate();
    protected bool ValidateProperty(string propertyName);
    protected string? GetError(string propertyName);
    protected void ClearError();
    protected void SetError(string message);
    protected void ClearValidation();
    protected Task ExecuteAsync(Func<Task> operation, string? fallbackError = null);
}
```

### RelayCommand

```csharp
public sealed class RelayCommand : ICommand
{
    public RelayCommand(Action execute, Func<bool>? canExecute = null);
    public bool CanExecute(object? parameter);
    public void Execute(object? parameter);
    public void RaiseCanExecuteChanged();
}
```

### AsyncRelayCommand

```csharp
public sealed class AsyncRelayCommand : ICommand
{
    public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null);
    public bool IsExecuting { get; }
    public bool CanExecute(object? parameter);
    public void Execute(object? parameter);
    public Task ExecuteAsync();
}
```

### Validator

```csharp
public sealed class Validator
{
    public Validator Rule(string propertyName, Func<object?, string?> validate);
    public Validator Required(string propertyName, string? message = null);
    public Validator Email(string propertyName, string? message = null);
    public Validator MaxLength(string propertyName, int maxLength, string? message = null);
    public Validator When(string propertyName, Func<bool> condition, Func<object?, string?> validate);
    public ValidationResult Validate(object target);
    public ValidationResult ValidateProperty(object target, string propertyName);
}
```

### Binding

```csharp
public static class MvvmBinding
{
    public static Binding<T> OneWay<T>(INotifyPropertyChanged source, string propertyName, Action? onChanged = null);
    public static TwoWayBinding<T> TwoWay<T>(INotifyPropertyChanged source, string propertyName, Action? onChanged = null);
}
```

## Navigation

### NavigationController

```csharp
public sealed class NavigationController
{
    public string CurrentPath { get; }
    public bool CanGoBack { get; }
    public IReadOnlyList<string> History { get; }
    public NavigationTransition CurrentTransition { get; }
    public IReadOnlyDictionary<string, string> CurrentParameters { get; }
    public IReadOnlyDictionary<string, string> CurrentQueryParameters { get; }

    public void Register(RouteDefinition route);
    public void Group(string prefix, Action<RouteGroupBuilder> configure);
    public void UseNotFound(Func<string, Widget> builder);
    public void UseStorage(INavigationStackStorage storage);

    public bool Start(string path);
    public bool Push(string path);
    public bool Replace(string path);
    public bool Pop();

    public void SetState<T>(string path, T value) where T : notnull;
    public T? GetState<T>(string path);
    public T? GetCurrentState<T>();
    public void ClearState(string path);

    public void SaveStack();
    public bool RestoreStack();
    public bool CanRestore { get; }
    public void ClearSavedStack();

    public string? ResolveDeepLink(string path);

    public event Action? Changed;
    public event Action<string>? NavigationCancelled;
    public event Action<NavigationEvent>? Navigated;
    public event Action<NavigationEvent>? NavigationCompleted;
    public event Func<NavigationEvent, CancellationToken, Task<bool>>? BeforeNavigate;
    public event Action<string>? NavigationFailed;
}
```

### RouteDefinition

```csharp
public sealed record RouteDefinition(
    string Path,
    Func<RouteContext, Widget> Builder,
    Func<RouteContext, bool>? CanActivate = null,
    NavigationTransition Transition = NavigationTransition.None);
```

## Theming

### ThemeData

```csharp
public sealed record ThemeData
{
    public static ThemeData Default { get; }
    public static ThemeData Dark { get; }

    public bool IsDark { get; init; }
    public UiColor Primary { get; init; }
    public UiColor Surface { get; init; }
    public UiColor Background { get; init; }
    public UiColor Text { get; init; }
    public UiColor MutedText { get; init; }
    public UiColor Border { get; init; }
    public UiColor Error { get; init; }
    public UiColor Success { get; init; }
}
```

### Application Builder

```csharp
MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options =>
    {
        options.Title = "My App";
        options.Width = 900;
        options.Height = 600;
        options.MinWidth = 640;
        options.MinHeight = 420;
    })
    .Run<MyApp>();
```

## Layout Engine

### Constraints

```csharp
public readonly record struct Constraints(
    double MinWidth,
    double MaxWidth,
    double MinHeight,
    double MaxHeight)
{
    public Size Smallest { get; }
    public Size Biggest { get; }
    public Size Constrain(Size size);
    public Constraints Tighten(Size? size = null);
}
```

### Geometry

```csharp
public readonly record struct Size(double Width, double Height);
public readonly record struct Offset(double X, double Y);
public readonly record struct Rect(double X, double Y, double Width, double Height);
```

### LayoutEngine

```csharp
public static class LayoutEngine
{
    public static LayoutNode Layout(Widget widget, Constraints constraints);
}
```

### LayoutNode

```csharp
public sealed record LayoutNode(
    Widget Widget,
    Rect Bounds,
    IReadOnlyList<LayoutNode> Children);
```
