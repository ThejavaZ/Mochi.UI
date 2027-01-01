# Architecture Decision Records

This directory contains Architecture Decision Records (ADRs) for Mochi.UI.

ADRs document significant architectural decisions, their context, and their
consequences.

## Format

Each ADR follows this structure:

1. **Status** — Proposed, Accepted, Deprecated, Superseded
2. **Context** — The problem or situation
3. **Decision** — What was decided
4. **Consequences** — Positive and negative outcomes
5. **Alternatives Considered** — Other options evaluated
6. **Exit Criteria** — When this decision should be revisited

## Index

| ADR | Title | Status |
|-----|-------|--------|
| [0001](0001-avalonia-temporary-backend.md) | Avalonia as Temporary Rendering Backend | Accepted |
| [0002](0002-reactive-state-usestate.md) | Reactive State via UseState | Accepted |
| [0003](0003-widget-element-render-tree.md) | Widget/Element/RenderObject Architecture | Accepted |
| [0004](0004-mvvm-optional-integration.md) | MVVM as Optional Integration | Accepted |
| [0005](0005-parent-local-layout-contract.md) | Parent-Local Layout Contract | Accepted |
| [0006](0006-non-truncating-text-by-default.md) | Non-Truncating Text by Default | Accepted |
| [0007](0007-reactive-theme-management.md) | Reactive Theme Management | Accepted |
| [0008](0008-hook-context-and-component-lifecycle.md) | Hook Context and Component Lifecycle | Proposed |
| [0009](0009-pragmatic-solid-policy.md) | Pragmatic SOLID Policy | Proposed |
| [0010](0010-convention-based-navigation.md) | Convention-Based Navigation and CLI Registration | Accepted |
| [0011](0011-effect-hooks-and-services.md) | Effect Hooks and Lightweight Services | Accepted |
| [0012](0012-core-container-and-view-widgets.md) | Core Container and View Widget Set | Accepted |
| [0013](0013-widget-catalog-wpf-reference.md) | Widget Catalog — WPF/Flutter Reference Inventory | Proposed |
| [0014](0014-forms-validation-and-wizard-navigation.md) | Forms, Validation and Wizard Navigation | Accepted |
| [0015](0015-cli-solution-workflow.md) | CLI Solution Workflow and Command Ergonomics | Accepted |
| [0016](0016-application-assets-and-resources.md) | Application Assets and Resources | Accepted |
| [0017](0017-cli-services-and-resource-generators.md) | CLI Services and Resource Generators | Accepted |
| [0018](0018-cli-update-and-frontend-generators.md) | CLI Update and Frontend Generators | Accepted |
| [0019](0019-application-architecture-standard.md) | Application Architecture Standard | Accepted |
| [0020](0020-design-system-presets.md) | Design System Presets | Proposed |
| [0021](0021-application-host-and-live-hot-reload.md) | Application Host API, Live Hot Reload and Configuration | Proposed |

## Creating an ADR

1. Copy the template below
2. Fill in the sections
3. Add to the index above
4. Create a PR

```markdown
# ADR-XXXX: Title

## Status

Accepted

## Context

The problem or situation.

## Decision

What was decided.

## Consequences

### Positive
- ...

### Negative
- ...

## Alternatives Considered

1. Option A — why not chosen
2. Option B — why not chosen

## Exit Criteria

When this decision should be revisited.
```
