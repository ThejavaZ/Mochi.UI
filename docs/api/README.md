# API Reference

Complete API documentation for Mochi.UI.

## Core

- [Widget](core.md#widget) — Base type for UI descriptions
- [Component](core.md#component) — Reusable UI unit with state
- [Modifier](core.md#modifier) — Layout configuration
- [State](core.md#state) — Reactive state container
- [ThemeData](core.md#themedata) — Theme design tokens

## Controls

- [Layout](controls.md#layout) — Column, Row, Box, Stack, Spacer
- [Content](controls.md#content) — Text, Icon, Image, Card
- [Form](controls.md#form) — Button, TextField, Checkbox, Select
- [Navigation](controls.md#navigation) — AppBar, Scaffold, NavigationBar
- [Feedback](controls.md#feedback) — ProgressBar, Alert, Snackbar

## Runtime

- [UseState](runtime.md#usestate) — Reactive local state
- [Lifecycle](runtime.md#lifecycle) — Mount, Update, Unmount
- [Scheduler](runtime.md#scheduler) — Batched updates
- [Reconciliation](runtime.md#reconciliation) — Element tree updates

## Layout

- [Constraints](layout.md#constraints) — Measurement constraints
- [LayoutEngine](layout.md#layoutengine) — Computes layout
- [Flex](layout.md#flex) — Expanded, Flexible

## Navigation

- [NavigationController](navigation.md#navigationcontroller) — Route management
- [RouteDefinition](navigation.md#routedefinition) — Route configuration
- [Transitions](navigation.md#transitions) — Navigation animations

## MVVM

- [ObservableObject](mvvm.md#observableobject) — Property change notification
- [ViewModel](mvvm.md#viewmodel) — Base with busy state
- [RelayCommand](mvvm.md#relaycommand) — Command pattern
- [Validator](mvvm.md#validator) — Fluent validation
- [Binding](mvvm.md#binding) — Data binding
