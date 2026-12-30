# ADR-0005: Parent-Local Layout Contract

## Status

Accepted

## Context

The first layout implementation mixed two coordinate systems. `LayoutApplicationShell`
passed propagated origins into slot layout and overwrote `Bounds`, while `LayoutColumn`,
`LayoutRow`, `LayoutOverlay`, `LayoutComponentView` and `LayoutCard` laid children out
from `(0,0)`. `ApplyLayout` interpreted every `LayoutNode.Bounds` as parent-local when
calling `Canvas.SetLeft/Top`, but used `GetNativeControl(root)` to choose the panel,
which unwrapped `Border` controls and separated the control being sized from the panel
where children were positioned.

Three defects followed:

1. Padding was applied twice: `RemoveInsets` reduced constraints and
   `ApplyModifier` wrapped the control in a `Border { Padding = ... }`.
2. `HasWrapper(control) = control is Border { Child: not null }` treated every
   native `Border` (`Card`, `AppBar`, `Drawer`, `Dialog`, `StatCard`, ...) as a
   padding wrapper, recreating those controls on every rebuild.
3. Children could be positioned inside a Canvas that did not own them, or left
   unparented at `(0,0)`, producing stacked widgets and
   `KeyNotFoundException` during `ApplyLayout`.

## Decision

Mochi adopts a **Flutter-like parent-local layout contract**:

- All `LayoutNode.Bounds.X/Y` are **local to the parent's content box**. The
  root node is `(0,0,W,H)`. `origin` is used only while arranging a node, never
  as an absolute coordinate mixed into `Bounds`.
- **Padding is handled solely by `LayoutEngine`** (`RemoveInsets`).
  `ApplyModifier` no longer wraps controls in padded `Border`s; the
  `HasWrapper`/`NeedsWrapper` heuristic and `GetNativeControl` are removed
  from `Render`/`ApplyLayout`.
- Every layout container exposes a `Canvas` as the owner of its children:
  `Column`, `Row`, `Box`, `Stack`, `Scaffold`, `ComponentView`, and `Card`
  (whose native `Border.Child` is a `Canvas` with no `Border.Padding`).
- `LayoutCard` applies its intrinsic 20 px content padding once and uses
  **two-pass measurement**: measure children against available parent width,
  compute the card's natural size, then re-lay children against the final card
  width so `Center()`/`Stretch` never measure against the parent viewport.
- `ApplyLayout` sizes `root` itself (never an unwrapped child), skips
  `AControls.Button` (content-sized), and positions a child **only when
  `ReferenceEquals(childControl.Parent, ownerCanvas)`**. Size assignment is
  guarded by an epsilon that also handles `double.NaN` initial widths and
  avoids redundant `SizeChanged → Rebuild` loops.

## Consequences

### Positive
- Card content stays inside the card; no silent overflow from centered children.
- Stable visual identity across rebuilds — Border-backed widgets are no longer recreated.
- Orphaned or mis-parented controls are never blindly positioned; stacking at `(0,0)` is eliminated.
- Rebuilds are idempotent (one rebuild on startup instead of ~21).
- Tests can assert containment (`child ⊆ parent - insets`) and finite control sizes deterministically.

### Negative
- Containers must expose a `Canvas` owner; native panels such as `StackPanel`/`DockPanel` cannot host layout-positioned children.
- Non-Canvas visuals (e.g. `AppBar`'s `DockPanel`) rely on Avalonia's own flow layout for their internal children.

## Alternatives Considered

1. **Recursive `Translate(node, dx, dy)` to make every Bounds absolute** — rejected: it duplicated offsets already applied by parent-local `Canvas.SetLeft/Top` and still required a single owner contract.
2. **Keep `Border` wrappers and stop subtracting insets in `RemoveInsets`** — rejected: it made the native control tree depend on modifier implementation details and kept the `HasWrapper` bug.
3. **Infer the owning panel via `GetNativeControl`** — rejected: it separated the sized control from the positioned child and was the direct source of `KeyNotFoundException`.

## Exit Criteria

Revisit when ADR-0001's temporary Avalonia backend is replaced by Mochi's own
renderer, or when scroll/overlay/absolute-positioned widgets require a separate
coordinate space.
