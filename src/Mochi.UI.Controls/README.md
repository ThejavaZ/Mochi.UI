# Mochi.UI.Controls

UI controls and composition widgets for Mochi applications.

This package provides all the widgets you need to build interfaces: layout, content, form controls, navigation, feedback, and surfaces.

## Installation

```bash
dotnet add package Mochi.UI.Controls
```

## Quick Start

Import the factory methods:

```csharp
using static Mochi.UI.Controls.Widgets;
```

Then compose your UI:

```csharp
Column(
    Text("Hello World"),
    Button("Click me", OnClick),
    TextField(value, "Placeholder", OnChanged));
```

## Layout Widgets

### Column

Arranges children vertically:

```csharp
Column(
    Text("First"),
    Text("Second"),
    Text("Third"));

Column(
    Modifier.Empty.Padding(24),
    Text("With padding"));
```

### Row

Arranges children horizontally:

```csharp
Row(
    Text("Left"),
    Spacer(16),
    Text("Right"));
```

### Box / Stack

Positions children overlaid:

```csharp
Box(
    backgroundImage,
    foregroundContent);
```

### Spacer

Adds empty space:

```csharp
Spacer(16)      // Horizontal gap
Spacer(0, 24)   // Vertical gap
```

### Core Surfaces and Lists

```csharp
Container(
    Text("A themed surface"))
    .WithStyle(new WidgetStyle
    {
        BackgroundRole = ThemeRole.Surface,
        CornerRadius = 12
    });

Grid(
    2,
    ListTile(Text("Users"), leading: Icon(IconKind.Home)),
    ListTile(Text("Settings"), leading: Icon(IconKind.Settings)));
```

`Container`, `Grid` and `ListTile` provide the common building blocks for
dashboards and settings screens. `WidgetStyle` supports semantic theme roles.

## Content Widgets

### Text

Displays text with configurable styles:

```csharp
Text("Hello World")

Text("Hello", fontSize: 28)

Text("Styled")
    .WithFontSize(28)
    .WithWeight(FontWeight.Bold)
    .WithSlant(FontSlant.Italic)
    .WithTextColor(new UiColor(255, 0, 0))
    .WithOverflow(TextOverflow.Ellipsis)
    .WithMaxLines(3);
```

Text-specific typography is grouped in `TextStyle`, while `Modifier` still
controls the widget's position and `WidgetStyle` controls shared visuals:

```csharp
Text("Dashboard")
    .WithTextStyle(TextStyle.Default with
    {
        FontSize = 40,
        Weight = FontWeight.Bold,
        Alignment = TextAlignment.Center,
        LetterSpacing = 0.5,
        LineHeight = 1.25,
        Transform = TextTransform.Uppercase,
        Underline = true
    });
```

`TextAlignment` aligns glyphs inside the text bounds; it is deliberately
different from `Modifier.Center()`, which positions the widget in its parent.

### Icon

Displays an icon:

```csharp
Icon(IconKind.Settings)
Icon(IconKind.Add, size: 32)
```

### IconButton

Clickable icon:

```csharp
IconButton(IconKind.Settings, OpenSettings)
```

### Image

Displays an image:

```csharp
Image("avatar.png")
Image("logo.png", width: 120, height: 80)
```

## Form Controls

### Button

Clickable button with variants and states:

```csharp
Button("Save", OnClick)

Button("Delete", OnClick)
    .WithVariant(ButtonVariant.Danger)

Button("Save", OnClick)
    .WithEnabled(false)

Button("Submit", OnClick)
    .WithLoading(true)
```

**Variants:** `Primary`, `Secondary`, `Danger`, `Ghost`

### TextField

Text input:

```csharp
TextField(value, "Email", value => email = value)
TextField(password, "Password", value => pw = value, isPassword: true)
```

### PasswordField

Password input with reveal button:

```csharp
PasswordField(password, "Password", value => pw = value)

// Without reveal button
PasswordField(password, "Password", onChanged, showRevealButton: false)
```

### Checkbox

Toggle checkbox:

```csharp
Checkbox(accepted, "Accept terms", value => accepted = value)
```

### Switch

Toggle switch:

```csharp
Switch(enabled, "Notifications", value => enabled = value)
```

### RadioButton

Single selection in a group:

```csharp
RadioButton(selected, "Option A", "group1", OnChanged)
RadioButton(selected, "Option B", "group1", OnChanged)
```

### Slider

Numeric range input:

```csharp
Slider(value, 0, 100, value => volume = value)
```

### Select

Dropdown:

```csharp
Select(selectedIndex, OnChanged, "Option A", "Option B", "Option C")
```

### DatePicker / TimePicker / Calendar

Date and time inputs:

```csharp
DatePicker(selectedDate, OnChanged)
TimePicker(selectedTime, OnChanged)
Calendar(selectedDate, OnChanged)
```

## Navigation Widgets

### Scaffold

Application shell with slots:

```csharp
Scaffold(
    appBar: AppBar("Title"),
    body: Content(),
    floatingActionButton: FloatingActionButton(IconKind.Add, OnClick),
    bottomBar: AdaptiveNavigation(0, 700, OnChanged, "Home", "Settings"),
    drawer: Drawer(isOpen, OnClose, Text("Menu")),
    dialog: Dialog(isOpen, "Title", OnClose, Text("Body")),
    snackbar: Snackbar("Saved", isVisible),
    bottomSheet: BottomSheet(isOpen, OnClose, Text("Sheet")));
```

### AppBar

Top app bar:

```csharp
AppBar("Dashboard")
    .WithBackButton(() => nav.Pop())
    .WithActions(
        IconButton(IconKind.Settings, OpenSettings),
        IconButton(IconKind.Search, OpenSearch))
    .WithCenterTitle()
```

### FloatingActionButton

Icon-only FAB (56x56):

```csharp
FloatingActionButton(IconKind.Add, OnClick)
```

### NavigationBar / NavigationRail / AdaptiveNavigation

Navigation with max 5 items:

```csharp
NavigationBar(0, OnChanged, "Home", "Search", "Cart", "Profile", "Settings")

AdaptiveNavigation(
    selectedIndex,
    breakpoint: 700,
    OnChanged,
    "Home", "Settings")
```

## Feedback Widgets

### ProgressBar / ProgressRing

```csharp
ProgressBar(65, 100)
ProgressBar(0, 100, isIndeterminate: true)
ProgressRing(isActive: true, size: 32)
```

### Alert / Snackbar / Tooltip

```csharp
Alert("Something went wrong", "Error")
Snackbar("Changes saved", isVisible)
Tooltip("Help text", targetWidget)
```

## Surface Widgets

### Card / Divider

```csharp
Card(
    Text("Title"),
    Divider(),
    Text("Content"));

Divider(thickness: 2)
```

### Dialog / Drawer / BottomSheet

```csharp
Dialog(isOpen, "Title", OnClose, Text("Body"))
Drawer(isOpen, OnClose, Text("Menu"), Button("Close", OnClose))
BottomSheet(isOpen, OnClose, Text("Content"))
```

### ScrollView / ListView

```csharp
ScrollView(child1, child2, child3)
ListView(item1, item2, item3)
```

## Dependencies

- `Mochi.UI.Core`
