# ADR-0006: Non-Truncating Text by Default

## Status

Accepted

## Context

In the counter template, `"CURRENT COUNT"` rendered as `"CURRENT COU"` inside its
`Card`. The cause was in the framework, not the template:

1. `IntrinsicSizing.Measure` estimated text width as
   `Length * FontSize * 0.55`, ignoring bold weight, uppercase glyphs and
   actual font metrics (92.95 px for `"CURRENT COUNT"`).
2. `ApplyLayout` wrote that estimate into `TextBlock.Width`. Avalonia's
   `TextWrapping.NoWrap` clipped the text at the forced width.
3. `Text.Overflow` defaulted to `TextOverflow.Clip`, and the renderer mapped
   both `Clip` and `Visible` to `TextTrimming.None` — so the default silently
   lost information.

A declarative UI framework should not drop content by default; truncation
must be an explicit developer decision.

## Decision

- `Text.Overflow` defaults to **`TextOverflow.Visible`** (documented on the
  property): text is never silently truncated.
- For `Visible`, the renderer sets `TextWrapping = Wrap` and `TextTrimming = None`,
  and `ApplyLayout` **does not force `Width` or `Height`** on `TextBlock` —
  Avalonia measures the text naturally.
- `TextOverflow.Ellipsis` explicitly opts into `TextTrimming.CharacterEllipsis`
  with a constrained width.
- `TextOverflow.Clip` remains available for callers who explicitly want clipping.
- `IntrinsicSizing.MeasureText` uses a conservative estimate:
  factor `0.72` for bold/semi-bold/extra-bold, `0.62` otherwise, multiplied by
  `1.10` when the text contains uppercase characters, so containers reserve
  enough width for centered labels.

## Consequences

### Positive
- No silent information loss: `"CURRENT COUNT"` renders completely inside its `Card`.
- Explicit `WithOverflow(TextOverflow.Ellipsis)` gives developers intentional control.
- Parent containers grow conservatively instead of underestimating text.

### Negative
- Long labels may wrap to two lines instead of shrinking or truncating.
- The conservative estimate is heuristic (not real font metrics), so cards can
  be slightly wider than strictly necessary.

## Alternatives Considered

1. **Keep `Clip` default and enlarge the template's Card** — rejected: fixes one
   template, not the framework; every developer would hit the same bug.
2. **Auto-grow container only, keep forced `Width`** — rejected: still clips when
   the forced width is narrower than the measured text.
3. **Full font-metric measurement in `LayoutEngine`** — deferred: `Mochi.UI.Layout`
   has no dependency on Avalonia or a text-shaping engine (see ADR-0001).

## Exit Criteria

Revisit when Mochi's own renderer (ADR-0001) can provide real text measurement
and `IntrinsicSizing.MeasureText` can be replaced by metric-based sizing.
