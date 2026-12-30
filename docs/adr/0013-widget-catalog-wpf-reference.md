# ADR-0013: Widget Catalog — WPF/Flutter Reference Inventory

## Status

Proposed

## Context

The team builds desktop applications with WPF, and several design references
come from Flutter. A full WPF/XAML element inventory was compiled as a
reference (19 categories). That inventory describes WPF, **not Mochi.UI**: some
items already exist under different names, some are XAML-specific constructs
with no meaning in pure C#, and some are heavyweight controls that belong in
optional installable packages rather than Core.

Two corrections against the current codebase (v0.1.8) are important:

- `CheckBox`, `Select` (ComboBox), `RadioButton`, `Slider`, `Calendar`,
  `DatePicker`, `TimePicker`, `TextField`, `PasswordField`, `Text`, `Divider`,
  `Tooltip`, `Image`, `ScrollView`, `ListView`, `Card`, `Dialog`, `Snackbar`,
  `BottomSheet`, `Alert`, `ProgressBar`, `ProgressRing`, `Switch`, `Button`,
  `IconButton`, `FloatingActionButton`, `StatCard`, `Column`, `Row`, `Box`,
  `Stack`, `Spacer`, `Scaffold`, `AppBar`, `NavigationBar`, `NavigationRail`,
  `AdaptiveNavigation`, `Drawer`, `FocusManager`, `MvvmBinding`, `RelayCommand`,
  `ThemeData`/`ThemeManager`, `Animation`/`Easing`/`UseAnimate`, `ErrorBoundary`,
  `ComponentView`, `Flow` (`If`/`ForEach`/`For`/`When`) and `Anchor` **already
  exist**.
- `UseState`, `HookContext` and `StatePersistence` already implement reactive
  local state (ADR-0008); `UseEffect`/`UseRef`/`UseMemo` are planned in ADR-0011.

## Decision

Classify every element of the WPF/Flutter reference inventory into five states:

| Marker | Meaning |
|--------|---------|
| ✅ **Core** | Already implemented in Mochi.UI 0.1.8 |
| 🔜 **Core 0.2** | Planned for core (ADR-0010/0011/0012) |
| 📦 **Package** | Optional installable package (e.g. `Mochi.UI.DataGrid`) |
| ⏸ **Deferred** | Not a priority for desktop 0.2 |
| ❌ **Out of scope** | XAML-only concept or internal WPF part; solved in C# or hidden by the renderer |

Do **not** replicate WPF 1:1. Keep three clear layers:
**Controls** (interaction/content), **Layouts** (containers/modifiers),
**Infrastructure** (state, theme, binding, navigation).
Heavyweight enterprise controls ship as **separate NuGet packages** that users
install via `mochi add` (Bun-style ecosystem, ADR-0009/0010).

---

## 1. Basic Controls

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Label`, `TextBlock` | ✅ `Text` | `FontSize`, `Weight`, `Slant`, `TextColor`, `Overflow` |
| `TextBox` | ✅ `TextField` | `Value`, `Placeholder`, `OnChanged`, `IsPassword` |
| `RichTextBox` | 📦 `Mochi.UI.RichText` | |
| `PasswordBox` | ✅ `PasswordField` | With optional reveal button |
| `MaskedTextBox` (not native WPF) | 📦 / ⏸ | Input formatting via `TextField` + MVVM validation |
| `AccessText` | ❌ | XAML mnemonic; use `AccessibilityInfo` (✅ Core) |
| `Run`, `Span`, `LineBreak` | 📦 `Mochi.UI.RichText` | Inline text model |
| `Hyperlink` | 📦 `Mochi.UI.RichText` | Or `Text` + `OnClick` in 0.2 |
| `Button` | ✅ `Button` | `Variant`, `IsEnabled`, `IsLoading` |
| `RepeatButton` | ⏸ | |
| `ToggleButton` | ✅ `Switch` / `IconButton` | `Switch` renders `ToggleSwitch` with visible thumb |
| `CheckBox` | ✅ `Checkbox` | **Already present** |
| `RadioButton` | ✅ `RadioButton` | `Group`, `IsSelected` |
| `HyperlinkButton` (not native WPF) | 📦 `Mochi.UI.RichText` | |
| `ComboBox`, `ComboBoxItem` | ✅ `Select` | `Options`, `SelectedIndex`, `OnChanged`; 🔜 generic items |
| `ListBox`, `ListBoxItem` | ✅ `ListView` | 🔜 selection + `MultiSelect` (0.2) |
| `Selector`, `SelectedItem`, `ItemsControl` | 🔜 `MultiSelect` / 📦 | Selection abstractions |

## 2. Data and Navigation

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `DataGrid` + all `DataGrid*Column`/`Row`/`Cell`/`ColumnHeader` | 📦 `Mochi.UI.DataGrid` | Installable enterprise package, not Core |
| `TreeView`, `TreeViewItem` | 📦 `Mochi.UI.TreeView` | |
| `TabControl`, `TabItem` | ✅ `NavigationBar` / `AdaptiveNavigation` + `NavigationController` | 📦 `Mochi.UI.Tabs` if explicit tab control needed |
| `Frame`, `Page`, `NavigationWindow` | ✅ `NavigationController` + `Pages/` (ADR-0010) | |
| `Menu`, `MenuItem`, `ContextMenu` | 📦 `Mochi.UI.Menus` / ⏸ | |
| `ToolBar`, `ToolBarTray`, `StatusBar`, `StatusBarItem` | ⏸ | |

## 3. Presentation and Organization

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Border` | 🔜 `Container` (ADR-0012), ✅ `Card` | |
| `GroupBox` | 🔜 `Container` with title / 📦 | |
| `Expander` | 📦 `Mochi.UI.Expander` | |
| `Separator` | ✅ `Divider` | |
| `ScrollViewer` | ✅ `ScrollView` | |
| `Viewbox`, `AdornerDecorator` | ⏸ | |
| `Popup` | ✅ `Dialog`/`BottomSheet`/`Tooltip` (partial) | ⏸ positioned popup |
| `ToolTip` | ✅ `Tooltip` | |
| `Image` | ✅ `Image` | |
| `Decorator`, `AccessText` | ❌ | WPF templating internals |

## 4. Layout Panels

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Panel` | ❌ | Abstract XAML base |
| `Grid`, `RowDefinition`, `ColumnDefinition`, `Grid.Row/Column/RowSpan/ColumnSpan`, `IsSharedSizeScope` | 🔜 `Grid` (ADR-0012) | Spans via modifier, no attached XAML properties |
| `StackPanel` | ✅ `Column`, `Row` | + `MainAxis`/`CrossAxis` |
| `DockPanel`, `Dock`, `LastChildFill` | ✅ `Anchor` + `Scaffold` | `Anchor.Bottom/Right/Left/Top/Center/Fill` |
| `WrapPanel` | ⏸ / 📦 `Mochi.UI.Wrap` | |
| `Canvas`, `Canvas.Left/Top/Right/Bottom/ZIndex` | ✅ `Box`/`Stack` + `Anchor` | Canvas is an internal native owner (ADR-0005) |
| `UniformGrid` | 🔜 `Grid` (uniform cells) / ⏸ | |
| `VirtualizingPanel`, `VirtualizingStackPanel` | ⏸ | Future layout-engine optimization |

## 5. Numeric and Progress

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Slider` | ✅ `Slider` | |
| `ProgressBar` | ✅ `ProgressBar` | |
| `ScrollBar`, `Track`, `Thumb`, `RangeBase`, `RepeatButton` | ❌ / ⏸ | Internal parts of `Slider`/`ScrollView` |

## 6. Date and Calendar

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Calendar`, `CalendarItem`, `CalendarDayButton`, `CalendarButton` | ✅ `Calendar` | Composite widget |
| `DatePicker`, `DatePickerTextBox` | ✅ `DatePicker` | |

## 7. Shapes and Vector Graphics

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Shape`, `Rectangle`, `Ellipse`, `Line`, `Path`, `Polygon`, `Polyline` | 📦 `Mochi.UI.Shapes` | |
| `Geometry*` (`RectangleGeometry`, `EllipseGeometry`, `LineGeometry`, `PathGeometry`, `GeometryGroup`, `CombinedGeometry`), `Drawing*`, `*Brush` | 📦 / ⏸ | Native renderer details (ADR-0001) |

## 8. Transforms and Composition

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `TranslateTransform`, `ScaleTransform`, `OpacityMask` | ✅ `AnimatedWidget` + `Modifier` | Opacity, translate, scale |
| `Transform`, `RotateTransform`, `SkewTransform`, `TransformGroup`, `MatrixTransform`, `RenderTransform`, `LayoutTransform` | 📦 `Mochi.UI.Transforms` | |

## 9. Animation

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `DoubleAnimation`, `ColorAnimation`, `PointAnimation`, `ThicknessAnimation`, `RectAnimation`, key frames, `Easing*`, `Storyboard`, `Timeline`, `Begin/Stop/Pause/Resume/SeekStoryboard` | ✅ `Mochi.UI.Animation` (`Animation`, `Easing`, `AnimationController`, `AnimationPresets`, `UseAnimate`, `AnimatedWidget`) | Cancelable `Task` scheduler (ADR-0008); XAML `Storyboard` syntax intentionally not ported |

## 10. Resources and Styles

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `ResourceDictionary`, `Style`, `Setter`, `Trigger`, `MultiTrigger`, `DataTrigger`, `MultiDataTrigger`, `Condition`, `ControlTemplate`, `DataTemplate`, `HierarchicalDataTemplate`, `ItemsPanelTemplate`, `FrameworkTemplate`, `VisualStateManager*`, `ComponentResourceKey`, `StaticResource`, `DynamicResource`, `EventSetter` | ✅ `ThemeData`/`ThemeManager`, `Modifier`, `Flow`, `Anchor` (equivalent), ❌ XAML markup extensions | Reactive styles in C#, no `StaticResource`/`DynamicResource` needed |

## 11. Content Composition

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `ContentControl`, `ContentPresenter`, `ItemsPresenter`, `ItemsPanel` | ✅ `ComponentView`, `Widget.GetChildren()`, `Flow` | |
| `ContentSource`, `HeaderedContentControl`, `HeaderedItemsControl`, `DataTemplateSelector`, `ItemContainerStyle*` | ❌ | XAML template machinery; expressed with C# helpers |

## 12. Multimedia

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Image` | ✅ `Image` | |
| `BitmapImage`, `BitmapFrame`, `CroppedBitmap`, `FormatConvertedBitmap`, `TransformedBitmap`, `WriteableBitmap`, `RenderTargetBitmap`, `BitmapCacheBrush` | ⏸ | |
| `MediaElement`, `MediaPlayer`, `MediaTimeline`, `VideoDrawing` | ⏸ | |

## 13. 3D

| WPF element | Mochi |
|-------------|-------|
| `Viewport3D`, `ModelVisual3D`, `Model3DGroup`, `GeometryModel3D`, `Model3D`, `MeshGeometry3D`, `PerspectiveCamera`, `OrthographicCamera`, `AmbientLight`, `DirectionalLight`, `PointLight`, `SpotLight`, `DiffuseMaterial`, `EmissiveMaterial`, `SpecularMaterial`, `MaterialGroup`, `Visual3D` | ⏸ / ❌ Out of scope for desktop 2D |

## 14. Windows and Applications

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Application`, `Window`, `WindowStyle`, `WindowStartupLocation`, `WindowState`, `UserControl`, `CustomControl` | ✅ `MochiApplication`, `AvaloniaApp`, `WindowOptions`, `Component` | |
| `WindowChrome`, `WindowInteropHelper` | ⏸ | Platform-specific |
| `Page`, `NavigationWindow`, `Frame` | ✅ `NavigationController` + `Pages/` (ADR-0010) | |
| `ResourceDictionary` | See §10 | |

## 15. Interaction and Behavior

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `FocusManager`, `KeyboardNavigation` | ✅ `Mochi.UI.Core/Accessibility.cs` (`FocusManager`, `FocusTrap`, `ScreenReader`), Tab/Escape in host | |
| `CommandBinding`, `RoutedCommand`, `RoutedUICommand`, `CommandManager` | ✅ `Mochi.UI.MVVM` (`RelayCommand`, `AsyncRelayCommand`, `[RelayCommand]`) | |
| `InputBinding`, `KeyBinding`, `MouseBinding`, `MouseGesture`, `KeyGesture` | ⏸ / 📦 | Host KeyDown + MVVM commands today |
| `EventTrigger`, `TriggerAction`, `BeginStoryboard`, `InvokeCommandAction` | ❌ | XAML triggers; use C# `OnClick`/`Flow` |

## 16. Binding and Data

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `Binding` | ✅ `MvvmBinding.OneWay`/`TwoWay` | |
| `DataContext`, `PropertyPath`, `BindingOperations` | ✅ `ViewModel` + `[ObservableProperty]` | |
| `MultiBinding`, `PriorityBinding`, `BindingGroup`, `CollectionViewSource` | ⏸ | |
| `XmlDataProvider`, `ObjectDataProvider`, `RelativeSource`, `XmlNamespaceMapping` | ❌ | XAML-specific |

## 17. Rich Text and Documents

| WPF element | Mochi | Notes |
|-------------|-------|-------|
| `FlowDocument*`, `DocumentViewer`, `FixedDocument*`, `FixedPage`, `PageContent`, `Paragraph`, `Section`, `BlockUIContainer`, `InlineUIContainer`, `List`, `ListItem`, `Table`, `TableRowGroup`, `TableRow`, `TableCell`, `Figure`, `Floater`, `Run`, `Span`, `Bold`, `Italic`, `Underline`, `Hyperlink` | 📦 `Mochi.UI.RichText` (subset) / ⏸ paginated documents | |

## 18. Additional and Specialized

| WPF element | Mochi |
|-------------|-------|
| `PasswordBox` | ✅ `PasswordField` |
| `ToolTip` | ✅ `Tooltip` |
| `Label` | ✅ `Text` |
| `Separator` | ✅ `Divider` |
| `ContextMenu` | 📦 `Mochi.UI.Menus` |
| `Expander`, `GroupBox` | 📦 / 🔜 `Container` |
| `Popup`, `StatusBar`, `ToolBar`, `AdornerLayer`, `AdornerDecorator` | ⏸ |
| `InkCanvas`, `InkPresenter`, `HwndHost`, `WindowsFormsHost`, `AccessText` | ❌ / ⏸ |

## 19. WPF Reference Example → Mochi Equivalence

The reference XAML (`Window` → `Grid` 220/* → sidebar `StackPanel` + main
`StackPanel` with `Label`, `TextBox`, `CheckBox`, `ComboBox`, `ProgressBar`,
`Button`) maps directly once ADR-0012 lands:

```csharp
Scaffold(
    topBar: AppBar("My Application"),
    body: Grid(
        columns: [220, 1],
        Container(
            Background = new UiColor(32, 35, 42),
            Column(Text("Dashboard"), Button("Home"), Button("Users"), Button("Settings"))),
        Column(
            Modifier.Empty.Padding(20),
            Text("Welcome"),
            TextField(placeholder: "Search..."),
            Checkbox(label: "Enable notifications"),
            Select(selectedIndex: 0, null, "Option 1", "Option 2"),
            ProgressBar(value: 65, maximum: 100),
            Button("Save", OnSave))));
```

Everything except `Grid` is already available in 0.1.8.

## Consequences

### Positive
- Single, shared inventory for roadmap, CLI packages and ADRs.
- Prevents duplicating controls that already exist (`Checkbox`, `Select`, `RadioButton`, …).
- Heavy controls (`DataGrid`, `TreeView`, `RichText`, `Shapes`) stay optional installable packages, keeping Core small (ADR-0009).

### Negative
- A large catalog needs governance; new widgets must pass the ADR-0005/0006/0009 checks.

## Alternatives Considered

1. **Port every WPF control into Core** — rejected: bloat, XAML-specific concepts, slow iteration.
2. **No catalog** — rejected: repeated "do we have X?" discussions and inconsistent naming.

## Exit Criteria

Review this inventory at each minor release; promote 📦 packages to Core only
when widely used, and update statuses as ADR-0010/0011/0012 are implemented.
