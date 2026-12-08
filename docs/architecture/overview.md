# Architecture Overview

How Mochi.UI is structured internally.

## High-Level Architecture

```text
┌─────────────────────────────────────────────┐
│            Application Layer                │
│   Components · ViewModels · Themes          │
├─────────────────────────────────────────────┤
│            Declarative UI Layer             │
│   Widgets · Composition · Modifiers         │
├─────────────────────────────────────────────┤
│            State Runtime Layer              │
│   UseState · Effects · Lifecycle            │
├─────────────────────────────────────────────┤
│            UI Runtime Layer                 │
│   Widget Tree → Element Tree → Render Tree  │
├─────────────────────────────────────────────┤
│            Layout Engine Layer              │
│   Constraints · Measure · Arrange           │
├─────────────────────────────────────────────┤
│            Rendering Layer                  │
│   Painter · Text · Images · Shapes          │
├─────────────────────────────────────────────┤
│            Platform Layer                   │
│   Windowing · Input · DPI · Clipboard       │
└─────────────────────────────────────────────┘
```

## Package Dependencies

```text
Mochi.UI.Core
    ↑
Mochi.UI.Runtime
    ↑
Mochi.UI.Controls
    ↑
Mochi.UI.Layout
    ↑
Mochi.UI.Hosting.Avalonia
    ↑
Application
```

**Rule:** Dependencies flow downward. Core never depends on higher layers.

## Three Trees

Mochi maintains three parallel trees:

### Widget Tree (Immutable)

Describes what should exist:

```csharp
Column(
    Text("Hello"),
    Button("Click", OnClick));
```

### Element Tree (Persistent)

Maintains identity and state:

```text
ColumnElement #001
├── TextElement #002 → Text("Hello")
└── ButtonElement #003 → Button("Click")
```

### Render Tree (Native)

Maps to platform controls:

```text
StackPanel
├── TextBlock
└── Button
```

## Update Flow

```text
State change
    ↓
Scheduler
    ↓
Component.Rebuild()
    ↓
Build() → new Widget tree
    ↓
ElementTree.Update() → reconcile
    ↓
AvaloniaRenderer.Render() → update native controls
    ↓
Display
```

## Key Design Decisions

See [Architecture Decisions](decisions/README.md) for detailed ADRs.

### Summary

1. **Avalonia as temporary backend** — Isolated in `Mochi.UI.Hosting.Avalonia`
2. **Own layout engine** — Independent of Avalonia's layout
3. **Reactive by default** — `UseState` triggers automatic updates
4. **MVVM optional** — Use it if you want, skip it if you don't
5. **No XAML** — Everything is C#
