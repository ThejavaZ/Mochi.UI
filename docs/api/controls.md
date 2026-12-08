# Controls API

## Layout Widgets

### Column

```csharp
public sealed record Column(IReadOnlyList<Widget> Children) : Widget
{
    public Column(params Widget[] children);
    public Column(Modifier modifier, params Widget[] children);
}
```

### Row

```csharp
public sealed record Row(IReadOnlyList<Widget> Children) : Widget
{
    public Row(params Widget[] children);
    public Row(Modifier modifier, params Widget[] children);
}
```

### Box / Stack

```csharp
public sealed record Box(IReadOnlyList<Widget> Children) : Widget;
public sealed record Stack(IReadOnlyList<Widget> Children) : Widget;
```

### Spacer

```csharp
public sealed record Spacer(double Width = 0, double Height = 0) : Widget;
```

## Content Widgets

### Text

```csharp
public sealed record Text(string Value, double FontSize = 24) : Widget
{
    public FontWeight Weight { get; init; }
    public FontSlant Slant { get; init; }
    public UiColor? TextColor { get; init; }
    public TextOverflow Overflow { get; init; }
    public int? MaxLines { get; init; }

    public Text WithFontSize(double size);
    public Text WithWeight(FontWeight weight);
    public Text WithSlant(FontSlant slant);
    public Text WithTextColor(UiColor color);
    public Text WithOverflow(TextOverflow overflow);
    public Text WithMaxLines(int lines);
}
```

### Icon

```csharp
public sealed record Icon(IconKind Kind, double Size = 24) : Widget;
```

### Image

```csharp
public sealed record Image(string Source, double Width = 0, double Height = 0) : Widget;
```

## Form Widgets

### Button

```csharp
public sealed record Button(string Label, Action OnClick) : Widget
{
    public ButtonVariant Variant { get; init; }
    public bool IsEnabled { get; init; }
    public bool IsLoading { get; init; }

    public Button WithVariant(ButtonVariant variant);
    public Button WithEnabled(bool enabled);
    public Button WithLoading(bool loading);
}
```

### TextField

```csharp
public sealed record TextField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool IsPassword = false) : Widget;
```

### PasswordField

```csharp
public sealed record PasswordField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool ShowRevealButton = true) : Widget;
```

### Checkbox

```csharp
public sealed record Checkbox(
    bool IsChecked = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;
```

### Switch

```csharp
public sealed record Switch(
    bool IsOn = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;
```

### Select

```csharp
public sealed record Select(
    IReadOnlyList<string> Options,
    int SelectedIndex = -1,
    Action<int>? OnChanged = null) : Widget;
```

## Navigation Widgets

### AppBar

```csharp
public sealed record AppBar(string Title) : Widget
{
    public Widget? Leading { get; init; }
    public IReadOnlyList<Widget> Actions { get; init; }
    public bool CenterTitle { get; init; }
    public bool ShowBackButton { get; init; }
    public Action? OnBack { get; init; }

    public AppBar WithLeading(Widget leading);
    public AppBar WithActions(params Widget[] actions);
    public AppBar WithCenterTitle(bool center = true);
    public AppBar WithBackButton(Action onBack);
}
```

### Scaffold

```csharp
public sealed record Scaffold(
    Widget Body,
    AppBar? TopBar = null,
    FloatingActionButton? Fab = null,
    Widget? BottomBar = null,
    Drawer? SideDrawer = null,
    Dialog? ModalDialog = null,
    Snackbar? SnackBar = null,
    BottomSheet? Sheet = null) : Widget;
```

### NavigationBar / AdaptiveNavigation

```csharp
public sealed record NavigationBar(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget;

public sealed record AdaptiveNavigation(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    double Breakpoint = 700,
    Action<int>? OnChanged = null) : Widget;
```

**Maximum items:** 5 (per mobile design guidelines)

## Feedback Widgets

### ProgressBar

```csharp
public sealed record ProgressBar(
    double Value = 0,
    double Maximum = 100,
    bool IsIndeterminate = false) : Widget;
```

### Alert

```csharp
public sealed record Alert(string Message, string Severity = "Info") : Widget;
```

### Snackbar

```csharp
public sealed record Snackbar(string Message, bool IsVisible = true) : Widget;
```

### Tooltip

```csharp
public sealed record Tooltip(string Message, Widget Child) : Widget;
```

## Overlay Widgets

### Dialog

```csharp
public sealed record Dialog(
    bool IsOpen,
    string Title,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget;
```

### Drawer

```csharp
public sealed record Drawer(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget;
```

### BottomSheet

```csharp
public sealed record BottomSheet(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget;
```
