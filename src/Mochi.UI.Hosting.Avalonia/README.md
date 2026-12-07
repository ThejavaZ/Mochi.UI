# Mochi.UI.Hosting.Avalonia

Temporary Avalonia backend for Mochi UI.

This package translates Mochi widgets, themes, and layout into Avalonia controls. It is the bridge between Mochi's declarative API and the Avalonia rendering engine.

> **Note:** Avalonia is a temporary backend. It will be replaced by Mochi's own renderer in the future. This isolation ensures the core packages remain platform-independent.

## Installation

```bash
dotnet add package Mochi.UI.Hosting.Avalonia
dotnet add package Avalonia.Desktop
```

## Quick Start

```csharp
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Core;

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
    .Run<MyAppPage>();
```

## What It Does

1. **Widget → Control mapping** — Translates Mochi widgets to Avalonia controls
2. **Theme application** — Applies `ThemeData` colors and styles
3. **Layout bridge** — Applies Mochi's `LayoutNode` bounds to Avalonia controls
4. **Input handling** — Connects events (click, text change, etc.)
5. **Window management** — Creates and manages the desktop window

## Widget Mapping

| Mochi Widget | Avalonia Control |
|-------------|-----------------|
| `Text` | `TextBlock` |
| `Button` | `Button` |
| `TextField` | `TextBox` |
| `Column` | `StackPanel` (Vertical) |
| `Row` | `StackPanel` (Horizontal) |
| `Box` / `Stack` | `Canvas` |
| `Card` | `Border` |
| `Image` | `Image` |
| `ScrollView` | `ScrollViewer` |

## Window Options

```csharp
.UseWindow(options =>
{
    options.Title = "Application Title";
    options.Width = 900;
    options.Height = 600;
    options.MinWidth = 640;
    options.MinHeight = 420;
    options.CanResize = true;
    options.CanMaximize = true;
    options.CanMinimize = true;
});
```

## Architecture

```text
Mochi Widget Tree
       ↓
Mochi Element Tree (persistent)
       ↓
AvaloniaRenderer (this package)
       ↓
Avalonia Controls
       ↓
Skia / GPU
```

The `AvaloniaRenderer` maintains a dictionary of `Element → Avalonia Control` mappings. On each update:

1. Widgets are reconciled in the `ElementTree`
2. Changed elements update their existing Avalonia controls
3. Layout bounds are applied from Mochi's `LayoutEngine`

## Dependencies

- `Mochi.UI.Core`
- `Mochi.UI.Runtime`
- `Mochi.UI.Controls`
- `Mochi.UI.Layout`
- `Avalonia`
- `Avalonia.Desktop`
