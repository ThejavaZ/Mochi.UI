# ADR-0001: Avalonia as Temporary Rendering Backend

## Status

Accepted

## Context

Mochi.UI needs a rendering backend to display UI on screen. Building a
complete renderer from scratch (windowing, text shaping, input handling,
GPU acceleration) would take months and delay validation of the core
thesis: that a declarative, reactive C# UI framework is viable.

## Decision

Use Avalonia as the temporary rendering and windowing backend for the
initial phases of Mochi.UI.

## Consequences

### Positive

- Windowing works immediately on Windows, Linux, and macOS.
- Text rendering, input handling, and DPI awareness are solved.
- Focus on validating the API, state management, and layout engine.
- Faster time to a working demo.

### Negative

- Mochi depends on Avalonia types in the hosting layer.
- Rendering behavior is controlled by Avalonia, not Mochi.
- Some Avalonia-specific bugs affect Mochi (e.g., input focus).

### Mitigations

- All Avalonia dependencies are isolated in `Mochi.UI.Hosting.Avalonia`.
- Core packages (`Mochi.UI.Core`, `Mochi.UI.Runtime`, `Mochi.UI.Controls`,
  `Mochi.UI.Layout`) have zero Avalonia references.
- The layout engine is Mochi-owned and independent of Avalonia.
- The `AvaloniaRenderer` translates Mochi widgets to Avalonia controls;
  replacing it with a custom renderer only requires implementing a new
  renderer class.

## Alternatives Considered

1. **Skia direct** — More control but requires solving windowing, text
   shaping, and input from scratch.
2. **SDL3 + Skia** — Good performance but significant integration work.
3. **Complete custom renderer** — Maximum control but months of work
   before any visible result.

## Exit Criteria

Replace Avalonia when Mochi's own renderer can:

- Open a window
- Render text with proper shaping
- Handle mouse, keyboard, and touch input
- Manage DPI and scaling
- Support basic animations
