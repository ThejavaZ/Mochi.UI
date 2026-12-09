using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// Font weight for text rendering.
/// </summary>
public enum FontWeight
{
    /// <summary>Normal font weight.</summary>
    Normal,
    /// <summary>Bold font weight.</summary>
    Bold,
    /// <summary>Light font weight.</summary>
    Light,
    /// <summary>Medium font weight.</summary>
    Medium,
    /// <summary>Semi-bold font weight.</summary>
    SemiBold,
    /// <summary>Extra-bold font weight.</summary>
    ExtraBold
}

/// <summary>
/// Font slant style for text rendering.
/// </summary>
public enum FontSlant
{
    /// <summary>Normal, upright text.</summary>
    Normal,
    /// <summary>Italic text.</summary>
    Italic,
    /// <summary>Oblique text.</summary>
    Oblique
}

/// <summary>
/// Text overflow behavior when content exceeds available space.
/// </summary>
public enum TextOverflow
{
    /// <summary>Clip text at the boundary.</summary>
    Clip,
    /// <summary>Show ellipsis (...) when text is truncated.</summary>
    Ellipsis,
    /// <summary>Allow text to overflow visibly.</summary>
    Visible
}

/// <summary>
/// A text display widget with configurable font properties.
/// </summary>
/// <param name="Value">The text content to display.</param>
/// <param name="FontSize">The font size in pixels. Default is 24.</param>
/// <example>
/// <code>
/// Text("Hello World")
/// Text("Hello", fontSize: 28)
/// Text("Hello").WithFontSize(28).Bold()
/// </code>
/// </example>
public sealed record Text(string Value, double FontSize = 24) : Widget
{
    /// <summary>Gets the font weight. Defaults to <see cref="FontWeight.Normal"/>.</summary>
    public FontWeight Weight { get; init; } = FontWeight.Normal;

    /// <summary>Gets the font slant style. Defaults to <see cref="FontSlant.Normal"/>.</summary>
    public FontSlant Slant { get; init; } = FontSlant.Normal;

    /// <summary>Gets the text color, or null to use the theme default.</summary>
    public UiColor? TextColor { get; init; }

    /// <summary>Gets the overflow behavior. Defaults to <see cref="TextOverflow.Clip"/>.</summary>
    public TextOverflow Overflow { get; init; } = TextOverflow.Clip;

    /// <summary>Gets the maximum number of lines to display, or null for unlimited.</summary>
    public int? MaxLines { get; init; }

    /// <summary>Creates a copy with the specified font size.</summary>
    public Text WithFontSize(double size) => this with { FontSize = size };

    /// <summary>Creates a copy with the specified font weight.</summary>
    public Text WithWeight(FontWeight weight) => this with { Weight = weight };

    /// <summary>Creates a copy with the specified font slant.</summary>
    public Text WithSlant(FontSlant slant) => this with { Slant = slant };

    /// <summary>Creates a copy with the specified text color.</summary>
    public Text WithTextColor(UiColor color) => this with { TextColor = color };

    /// <summary>Creates a copy with the specified overflow behavior.</summary>
    public Text WithOverflow(TextOverflow overflow) => this with { Overflow = overflow };

    /// <summary>Creates a copy with the specified maximum lines.</summary>
    public Text WithMaxLines(int lines) => this with { MaxLines = lines };
}

/// <summary>
/// Icon kinds available in the Mochi icon system.
/// </summary>
public enum IconKind
{
    /// <summary>Add/plus icon.</summary>
    Add,
    /// <summary>Close/X icon.</summary>
    Close,
    /// <summary>Menu/hamburger icon.</summary>
    Menu,
    /// <summary>Settings/gear icon.</summary>
    Settings,
    /// <summary>Visible/eye icon.</summary>
    Visibility,
    /// <summary>Hidden/eye-off icon.</summary>
    VisibilityOff,
    /// <summary>Home icon.</summary>
    Home,
    /// <summary>Search/magnifier icon.</summary>
    Search,
    /// <summary>Back arrow icon.</summary>
    ArrowBack,
    /// <summary>More/ellipsis icon.</summary>
    More
}

/// <summary>
/// Displays a single icon.
/// </summary>
/// <param name="Kind">The icon kind to display.</param>
/// <param name="Size">The icon size in pixels. Default is 24.</param>
/// <example>
/// <code>
/// Icon(IconKind.Settings)
/// Icon(IconKind.Add, size: 32)
/// </code>
/// </example>
public sealed record Icon(IconKind Kind, double Size = 24) : Widget;

/// <summary>
/// A clickable icon button.
/// </summary>
/// <param name="Kind">The icon kind to display.</param>
/// <param name="OnClick">Callback invoked when the button is clicked.</param>
/// <param name="Size">The button size in pixels. Default is 40.</param>
/// <example>
/// <code>
/// IconButton(IconKind.Settings, OpenSettings)
/// </code>
/// </example>
public sealed record IconButton(
    IconKind Kind,
    Action OnClick,
    double Size = 40) : Widget;

/// <summary>
/// Wraps content with a navigation transition animation.
/// </summary>
/// <param name="Child">The child widget to animate.</param>
/// <param name="Transition">The transition style. Default is <see cref="NavigationTransition.None"/>.</param>
/// <example>
/// <code>
/// AnimatedContent(page, NavigationTransition.Fade)
/// </code>
/// </example>
public sealed record AnimatedContent(
    Widget Child,
    NavigationTransition Transition = NavigationTransition.None) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}

/// <summary>
/// Arranges children vertically in a column layout.
/// </summary>
/// <param name="Children">The child widgets to arrange.</param>
/// <example>
/// <code>
/// Column(Text("Hello"), Text("World"))
/// Column(Modifier.Empty.Padding(24), Text("Hello"))
/// </code>
/// </example>
public sealed record Column(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Column from child widgets.</summary>
    public Column(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Column with a layout modifier.</summary>
    public Column(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Arranges children horizontally in a row layout.
/// </summary>
/// <param name="Children">The child widgets to arrange.</param>
/// <example>
/// <code>
/// Row(Text("Left"), Text("Right"))
/// </code>
/// </example>
public sealed record Row(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Row from child widgets.</summary>
    public Row(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Row with a layout modifier.</summary>
    public Row(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Positions children overlaid on top of each other.
/// </summary>
/// <param name="Children">The child widgets to overlay.</param>
/// <example>
/// <code>
/// Box(backgroundImage, foregroundContent)
/// </code>
/// </example>
public sealed record Box(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Box from child widgets.</summary>
    public Box(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Box with a layout modifier.</summary>
    public Box(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Positions children overlaid on top of each other, with later children on top.
/// Alias for <see cref="Box"/>.
/// </summary>
/// <param name="Children">The child widgets to stack.</param>
public sealed record Stack(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Stack from child widgets.</summary>
    public Stack(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Stack with a layout modifier.</summary>
    public Stack(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// An empty spacer widget for adding gaps between elements.
/// </summary>
/// <param name="Width">Horizontal space in pixels. Default is 0.</param>
/// <param name="Height">Vertical space in pixels. Default is 0.</param>
/// <example>
/// <code>
/// Spacer(16)       // 16px horizontal gap
/// Spacer(0, 24)    // 24px vertical gap
/// </code>
/// </example>
public sealed record Spacer(double Width = 0, double Height = 0) : Widget;

/// <summary>
/// Visual variant for button styling.
/// </summary>
public enum ButtonVariant
{
    /// <summary>Primary action button with filled background.</summary>
    Primary,
    /// <summary>Secondary action button with subtle background.</summary>
    Secondary,
    /// <summary>Destructive action button with red background.</summary>
    Danger,
    /// <summary>Ghost button with transparent background.</summary>
    Ghost
}

/// <summary>
/// A clickable button with configurable variant, enabled state, and loading state.
/// </summary>
/// <param name="Label">The button text label.</param>
/// <param name="OnClick">Callback invoked when the button is clicked.</param>
/// <example>
/// <code>
/// Button("Save", OnClick)
/// Button("Delete", OnClick).WithVariant(ButtonVariant.Danger)
/// Button("Save", OnClick).WithEnabled(false)
/// Button("Submit", OnClick).WithLoading(true)
/// </code>
/// </example>
public sealed record Button(string Label, Action OnClick) : Widget
{
    /// <summary>Gets the visual variant. Defaults to <see cref="ButtonVariant.Primary"/>.</summary>
    public ButtonVariant Variant { get; init; } = ButtonVariant.Primary;

    /// <summary>Gets whether the button is enabled. Defaults to true.</summary>
    public bool IsEnabled { get; init; } = true;

    /// <summary>Gets whether the button shows a loading state. Defaults to false.</summary>
    public bool IsLoading { get; init; } = false;

    /// <summary>Creates a Button with a layout modifier.</summary>
    public Button(Modifier modifier, string label, Action onClick) : this(label, onClick)
    {
        Layout = modifier;
    }

    /// <summary>Creates a copy with the specified visual variant.</summary>
    public Button WithVariant(ButtonVariant variant) => this with { Variant = variant };

    /// <summary>Creates a copy with the specified enabled state.</summary>
    public Button WithEnabled(bool enabled) => this with { IsEnabled = enabled };

    /// <summary>Creates a copy with the specified loading state.</summary>
    public Button WithLoading(bool loading) => this with { IsLoading = loading };
}

/// <summary>
/// A text input field with optional password mode.
/// </summary>
/// <param name="Value">The current text value.</param>
/// <param name="Placeholder">Placeholder text when empty.</param>
/// <param name="OnChanged">Callback invoked when the text changes.</param>
/// <param name="IsPassword">Whether to mask the input as password.</param>
/// <example>
/// <code>
/// TextField(email, "Email", value => email = value)
/// TextField(password, "Password", value => password = value, isPassword: true)
/// </code>
/// </example>
public sealed record TextField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool IsPassword = false) : Widget;

/// <summary>
/// A password input field with optional reveal button.
/// </summary>
/// <param name="Value">The current password value.</param>
/// <param name="Placeholder">Placeholder text when empty.</param>
/// <param name="OnChanged">Callback invoked when the text changes.</param>
/// <param name="ShowRevealButton">Whether to show the show/hide password button. Default is true.</param>
/// <example>
/// <code>
/// PasswordField(password, "Password", value => password = value)
/// PasswordField(password, "Password", value => password = value, showRevealButton: false)
/// </code>
/// </example>
public sealed record PasswordField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool ShowRevealButton = true) : Widget;

/// <summary>
/// A dropdown select control.
/// </summary>
/// <param name="Options">The list of option strings.</param>
/// <param name="SelectedIndex">The index of the selected option. Default is -1 (none).</param>
/// <param name="OnChanged">Callback invoked when selection changes.</param>
/// <example>
/// <code>
/// Select(0, value => selected = value, "Option A", "Option B")
/// </code>
/// </example>
public sealed record Select(
    IReadOnlyList<string> Options,
    int SelectedIndex = -1,
    Action<int>? OnChanged = null) : Widget
{
    /// <summary>Creates a Select from option strings.</summary>
    public Select(
        int selectedIndex = -1,
        Action<int>? onChanged = null,
        params string[] options) :
        this((IReadOnlyList<string>)options, selectedIndex, onChanged) { }
}

/// <summary>
/// A date picker control.
/// </summary>
/// <param name="SelectedDate">The selected date, or null.</param>
/// <param name="OnChanged">Callback invoked when the date changes.</param>
public sealed record DatePicker(
    DateTime? SelectedDate = null,
    Action<DateTime?>? OnChanged = null) : Widget;

/// <summary>
/// A time picker control.
/// </summary>
/// <param name="SelectedTime">The selected time, or null.</param>
/// <param name="OnChanged">Callback invoked when the time changes.</param>
public sealed record TimePicker(
    TimeSpan? SelectedTime = null,
    Action<TimeSpan?>? OnChanged = null) : Widget;

/// <summary>
/// A calendar control for date selection.
/// </summary>
/// <param name="SelectedDate">The selected date, or null.</param>
/// <param name="OnChanged">Callback invoked when the date changes.</param>
public sealed record Calendar(
    DateTime? SelectedDate = null,
    Action<DateTime?>? OnChanged = null) : Widget;

/// <summary>
/// A checkbox control with label.
/// </summary>
/// <param name="IsChecked">Whether the checkbox is checked.</param>
/// <param name="Label">The label text.</param>
/// <param name="OnChanged">Callback invoked when the checked state changes.</param>
/// <example>
/// <code>
/// Checkbox(accepted, "Accept terms", value => accepted = value)
/// </code>
/// </example>
public sealed record Checkbox(
    bool IsChecked = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;

/// <summary>
/// A toggle switch control with label.
/// </summary>
/// <param name="IsOn">Whether the switch is on.</param>
/// <param name="Label">The label text.</param>
/// <param name="OnChanged">Callback invoked when the switch state changes.</param>
public sealed record Switch(
    bool IsOn = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;

/// <summary>
/// A radio button control for single selection within a group.
/// </summary>
/// <param name="IsSelected">Whether this radio button is selected.</param>
/// <param name="Label">The label text.</param>
/// <param name="Group">The group name for mutual exclusivity.</param>
/// <param name="OnChanged">Callback invoked when the selection changes.</param>
public sealed record RadioButton(
    bool IsSelected = false,
    string Label = "",
    string Group = "default",
    Action<bool>? OnChanged = null) : Widget;

/// <summary>
/// A slider control for selecting a numeric value within a range.
/// </summary>
/// <param name="Value">The current value.</param>
/// <param name="Minimum">The minimum value.</param>
/// <param name="Maximum">The maximum value.</param>
/// <param name="OnChanged">Callback invoked when the value changes.</param>
public sealed record Slider(
    double Value = 0,
    double Minimum = 0,
    double Maximum = 1,
    Action<double>? OnChanged = null) : Widget;

/// <summary>
/// A horizontal progress bar.
/// </summary>
/// <param name="Value">The current progress value.</param>
/// <param name="Maximum">The maximum progress value. Default is 100.</param>
/// <param name="IsIndeterminate">Whether to show an indeterminate animation.</param>
public sealed record ProgressBar(
    double Value = 0,
    double Maximum = 100,
    bool IsIndeterminate = false) : Widget;

/// <summary>
/// A circular progress indicator.
/// </summary>
/// <param name="IsActive">Whether the ring is animating.</param>
/// <param name="Size">The ring size in pixels. Default is 32.</param>
public sealed record ProgressRing(bool IsActive = true, double Size = 32) : Widget;

/// <summary>
/// A horizontal divider line.
/// </summary>
/// <param name="Thickness">The line thickness in pixels. Default is 1.</param>
public sealed record Divider(double Thickness = 1) : Widget;

/// <summary>
/// A surface container with background and border.
/// </summary>
/// <param name="Children">The child widgets contained in the card.</param>
/// <example>
/// <code>
/// Card(Text("Title"), Divider(), Text("Content"))
/// </code>
/// </example>
public sealed record Card(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Card from child widgets.</summary>
    public Card(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Card with a layout modifier.</summary>
    public Card(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Displays an image from a file path.
/// </summary>
/// <param name="Source">The image file path.</param>
/// <param name="Width">The image width in pixels, or 0 for auto.</param>
/// <param name="Height">The image height in pixels, or 0 for auto.</param>
public sealed record Image(string Source, double Width = 0, double Height = 0) : Widget;

/// <summary>
/// A scrollable container for content that exceeds available space.
/// </summary>
/// <param name="Children">The child widgets to make scrollable.</param>
public sealed record ScrollView(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a ScrollView from child widgets.</summary>
    public ScrollView(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// A scrollable list of items.
/// </summary>
/// <param name="Children">The child widgets representing list items.</param>
public sealed record ListView(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a ListView from child widgets.</summary>
    public ListView(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// A modal dialog overlay.
/// </summary>
/// <param name="IsOpen">Whether the dialog is visible.</param>
/// <param name="Title">The dialog title.</param>
/// <param name="Children">The child widgets inside the dialog.</param>
/// <param name="OnClose">Callback invoked when the dialog should close.</param>
/// <example>
/// <code>
/// Dialog(isOpen, "Confirm", () => isOpen = false, Text("Are you sure?"))
/// </code>
/// </example>
public sealed record Dialog(
    bool IsOpen,
    string Title,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null,
    bool FocusTrap = true) : Widget
{
    /// <summary>Creates a Dialog with children.</summary>
    public Dialog(
        bool isOpen,
        string title,
        Action? onClose,
        params Widget[] children) :
        this(isOpen, title, (IReadOnlyList<Widget>)children, onClose) { }

    /// <summary>Creates a Dialog without close callback.</summary>
    public Dialog(bool isOpen, string title, params Widget[] children) :
        this(isOpen, title, (IReadOnlyList<Widget>)children, null) { }

    /// <summary>Creates a copy with focus trapping enabled or disabled.</summary>
    public Dialog WithFocusTrap(bool enabled = true) =>
        this with { FocusTrap = enabled };

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// An inline alert message.
/// </summary>
/// <param name="Message">The alert message.</param>
/// <param name="Severity">The severity level: "Info", "Warning", "Error", or "Success".</param>
public sealed record Alert(string Message, string Severity = "Info") : Widget;

/// <summary>
/// A transient snackbar notification.
/// </summary>
/// <param name="Message">The notification message.</param>
/// <param name="IsVisible">Whether the snackbar is visible.</param>
public sealed record Snackbar(string Message, bool IsVisible = true) : Widget;

/// <summary>
/// A bottom sheet overlay panel.
/// </summary>
/// <param name="IsOpen">Whether the sheet is visible.</param>
/// <param name="Children">The child widgets inside the sheet.</param>
/// <param name="OnClose">Callback invoked when the sheet should close.</param>
public sealed record BottomSheet(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    /// <summary>Creates a BottomSheet with children.</summary>
    public BottomSheet(bool isOpen, Action? onClose, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, onClose) { }

    /// <summary>Creates a BottomSheet without close callback.</summary>
    public BottomSheet(bool isOpen, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, null) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// A tooltip that appears on hover/focus of its child.
/// </summary>
/// <param name="Message">The tooltip message.</param>
/// <param name="Child">The target widget that triggers the tooltip.</param>
/// <example>
/// <code>
/// Tooltip("Save your work", Button("Save", OnClick))
/// </code>
/// </example>
public sealed record Tooltip(string Message, Widget Child) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}

/// <summary>
/// A statistics display card showing a metric value and change indicator.
/// </summary>
/// <param name="Label">The metric label.</param>
/// <param name="Value">The metric value to display.</param>
/// <param name="Change">Change indicator (e.g. "+12%", "-2%").</param>
public sealed record StatCard(string Label, string Value, string Change) : Widget;

/// <summary>
/// A top app bar with title, leading widget, and action buttons.
/// </summary>
/// <param name="Title">The bar title text.</param>
/// <example>
/// <code>
/// AppBar("Dashboard")
///     .WithBackButton(() => nav.Pop())
///     .WithActions(IconButton(IconKind.Settings, OpenSettings))
///     .WithCenterTitle()
/// </code>
/// </example>
public sealed record AppBar(string Title) : Widget
{
    /// <summary>Gets the leading widget (e.g., back button or menu icon).</summary>
    public Widget? Leading { get; init; }

    /// <summary>Gets the action widgets displayed on the right side.</summary>
    public IReadOnlyList<Widget> Actions { get; init; } = [];

    /// <summary>Gets whether the title is centered. Default is false.</summary>
    public bool CenterTitle { get; init; } = false;

    /// <summary>Gets whether a back button is shown. Default is false.</summary>
    public bool ShowBackButton { get; init; } = false;

    /// <summary>Gets the callback for the back button.</summary>
    public Action? OnBack { get; init; }

    /// <summary>Creates a copy with a leading widget.</summary>
    public AppBar WithLeading(Widget leading) => this with { Leading = leading };

    /// <summary>Creates a copy with action widgets.</summary>
    public AppBar WithActions(params Widget[] actions) => this with { Actions = actions };

    /// <summary>Creates a copy with centered title.</summary>
    public AppBar WithCenterTitle(bool center = true) => this with { CenterTitle = center };

    /// <summary>Creates a copy with a back button.</summary>
    public AppBar WithBackButton(Action onBack) => this with { ShowBackButton = true, OnBack = onBack };
}

/// <summary>
/// A floating action button with an icon, styled like Flutter's FAB.
/// </summary>
/// <param name="Icon">The icon to display.</param>
/// <param name="OnClick">Callback invoked when clicked.</param>
/// <example>
/// <code>
/// FloatingActionButton(IconKind.Add, () => CreateItem())
/// </code>
/// </example>
public sealed record FloatingActionButton(IconKind Icon, Action OnClick) : Widget;

/// <summary>
/// The application shell layout with slots for app bar, body, FAB, navigation,
/// drawer, dialog, snackbar, and bottom sheet.
/// </summary>
/// <param name="Body">The main content area.</param>
/// <param name="TopBar">Optional top app bar.</param>
/// <param name="Fab">Optional floating action button.</param>
/// <param name="BottomBar">Optional bottom navigation.</param>
/// <param name="SideDrawer">Optional side drawer.</param>
/// <param name="ModalDialog">Optional modal dialog overlay.</param>
/// <param name="SnackBar">Optional snackbar notification.</param>
/// <param name="Sheet">Optional bottom sheet overlay.</param>
/// <example>
/// <code>
/// Scaffold(
///     appBar: AppBar("Dashboard"),
///     body: Content(),
///     bottomBar: AdaptiveNavigation(0, 700, null, "Home", "Settings"));
/// </code>
/// </example>
public sealed record Scaffold(
    Widget Body,
    AppBar? TopBar = null,
    FloatingActionButton? Fab = null,
    Widget? BottomBar = null,
    Drawer? SideDrawer = null,
    Dialog? ModalDialog = null,
    Snackbar? SnackBar = null,
    BottomSheet? Sheet = null) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() =>
        new Widget?[] { TopBar, Body, Fab, BottomBar, SideDrawer, ModalDialog, SnackBar, Sheet }
            .OfType<Widget>()
            .ToArray();
}

/// <summary>
/// Maximum items allowed in navigation bars per mobile design guidelines.
/// </summary>
public static class NavigationLimits
{
    /// <summary>The maximum number of navigation items (5 per Material Design).</summary>
    public const int MaxItems = 5;
}

/// <summary>
/// A bottom navigation bar with a maximum of 5 items.
/// </summary>
/// <param name="Items">The navigation item labels. Only the first 5 are displayed.</param>
/// <param name="SelectedIndex">The index of the selected item.</param>
/// <param name="OnChanged">Callback invoked when selection changes.</param>
/// <example>
/// <code>
/// NavigationBar(0, value => selected = value, "Home", "Search", "Cart", "Profile", "Settings")
/// </code>
/// </example>
public sealed record NavigationBar(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget
{
    /// <summary>Gets the items limited to <see cref="NavigationLimits.MaxItems"/>.</summary>
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    /// <summary>Creates a NavigationBar from item strings.</summary>
    public NavigationBar(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, onChanged) { }
}

/// <summary>
/// A vertical navigation rail with a maximum of 5 items.
/// </summary>
/// <param name="Items">The navigation item labels. Only the first 5 are displayed.</param>
/// <param name="SelectedIndex">The index of the selected item.</param>
/// <param name="OnChanged">Callback invoked when selection changes.</param>
public sealed record NavigationRail(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget
{
    /// <summary>Gets the items limited to <see cref="NavigationLimits.MaxItems"/>.</summary>
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    /// <summary>Creates a NavigationRail from item strings.</summary>
    public NavigationRail(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, onChanged) { }
}

/// <summary>
/// A navigation bar that adapts between horizontal (mobile) and vertical (desktop) layout.
/// </summary>
/// <param name="Items">The navigation item labels. Only the first 5 are displayed.</param>
/// <param name="SelectedIndex">The index of the selected item.</param>
/// <param name="Breakpoint">The viewport width below which mobile layout is used. Default is 700.</param>
/// <param name="OnChanged">Callback invoked when selection changes.</param>
/// <example>
/// <code>
/// AdaptiveNavigation(0, 700, value => selected = value, "Home", "Settings")
/// </code>
/// </example>
public sealed record AdaptiveNavigation(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    double Breakpoint = 700,
    Action<int>? OnChanged = null) : Widget
{
    /// <summary>Gets the items limited to <see cref="NavigationLimits.MaxItems"/>.</summary>
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    /// <summary>Creates an AdaptiveNavigation from item strings.</summary>
    public AdaptiveNavigation(
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, breakpoint, onChanged) { }
}

/// <summary>
/// A side drawer panel that slides in from the edge.
/// </summary>
/// <param name="IsOpen">Whether the drawer is visible.</param>
/// <param name="Children">The child widgets inside the drawer.</param>
/// <param name="OnClose">Callback invoked when the drawer should close.</param>
/// <example>
/// <code>
/// Drawer(isOpen, () => isOpen = false, Text("Menu"), Button("Home", GoHome))
/// </code>
/// </example>
public sealed record Drawer(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    /// <summary>Creates a Drawer with children.</summary>
    public Drawer(bool isOpen, Action? onClose, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, onClose) { }

    /// <summary>Creates a Drawer without close callback.</summary>
    public Drawer(bool isOpen, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, null) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Declarative factory methods for creating Mochi widgets without constructor noise.
/// Import with <c>using static Mochi.UI.Controls.Widgets;</c>.
/// </summary>
/// <example>
/// <code>
/// using static Mochi.UI.Controls.Widgets;
///
/// Column(
///     Text("Hello"),
///     Button("Click", OnClick));
/// </code>
/// </example>
public static class Widgets
{
    /// <summary>Creates a <see cref="Column"/> with child widgets.</summary>
    public static Column Column(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Column"/> with a layout modifier.</summary>
    public static Column Column(Modifier modifier, params Widget[] children) => new(modifier, children);

    /// <summary>Creates a <see cref="Row"/> with child widgets.</summary>
    public static Row Row(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Row"/> with a layout modifier.</summary>
    public static Row Row(Modifier modifier, params Widget[] children) => new(modifier, children);

    /// <summary>Creates a <see cref="Box"/> with child widgets.</summary>
    public static Box Box(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Box"/> with a layout modifier.</summary>
    public static Box Box(Modifier modifier, params Widget[] children) => new(modifier, children);

    /// <summary>Creates a <see cref="Stack"/> with child widgets.</summary>
    public static Stack Stack(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Stack"/> with a layout modifier.</summary>
    public static Stack Stack(Modifier modifier, params Widget[] children) => new(modifier, children);

    /// <summary>Creates a <see cref="Spacer"/> with the specified dimensions.</summary>
    public static Spacer Spacer(double width = 0, double height = 0) => new(width, height);

    /// <summary>Creates a <see cref="Text"/> widget.</summary>
    public static Text Text(string value, double fontSize = 24) => new(value, fontSize);

    /// <summary>Creates an <see cref="Icon"/> widget.</summary>
    public static Icon Icon(IconKind kind, double size = 24) => new(kind, size);

    /// <summary>Creates an <see cref="IconButton"/> widget.</summary>
    public static IconButton IconButton(IconKind kind, Action onClick, double size = 40) =>
        new(kind, onClick, size);

    /// <summary>Creates an <see cref="AnimatedContent"/> wrapper.</summary>
    public static AnimatedContent AnimatedContent(
        Widget child,
        NavigationTransition transition = NavigationTransition.None) =>
        new(child, transition);

    /// <summary>Creates a <see cref="Button"/> with default primary variant.</summary>
    public static Button Button(string label, Action onClick) => new(label, onClick);

    /// <summary>Creates a <see cref="Button"/> with a layout modifier.</summary>
    public static Button Button(Modifier modifier, string label, Action onClick) =>
        new(modifier, label, onClick);

    /// <summary>Creates a <see cref="Button"/> with all options.</summary>
    public static Button Button(
        string label,
        Action onClick,
        ButtonVariant variant = ButtonVariant.Primary,
        bool isEnabled = true,
        bool isLoading = false)
    {
        var button = new Button(label, onClick);
        return button with
        {
            Variant = variant,
            IsEnabled = isEnabled,
            IsLoading = isLoading
        };
    }

    /// <summary>Creates a <see cref="TextField"/> widget.</summary>
    public static TextField TextField(
        string value = "",
        string placeholder = "",
        Action<string>? onChanged = null,
        bool isPassword = false) =>
        new(value, placeholder, onChanged, isPassword);

    /// <summary>Creates a <see cref="PasswordField"/> widget.</summary>
    public static PasswordField PasswordField(
        string value = "",
        string placeholder = "",
        Action<string>? onChanged = null,
        bool showRevealButton = true) =>
        new(value, placeholder, onChanged, showRevealButton);

    /// <summary>Creates a <see cref="Select"/> widget.</summary>
    public static Select Select(
        int selectedIndex = -1,
        Action<int>? onChanged = null,
        params string[] options) =>
        new(options, selectedIndex, onChanged);

    /// <summary>Creates a <see cref="DatePicker"/> widget.</summary>
    public static DatePicker DatePicker(
        DateTime? selectedDate = null,
        Action<DateTime?>? onChanged = null) =>
        new(selectedDate, onChanged);

    /// <summary>Creates a <see cref="TimePicker"/> widget.</summary>
    public static TimePicker TimePicker(
        TimeSpan? selectedTime = null,
        Action<TimeSpan?>? onChanged = null) =>
        new(selectedTime, onChanged);

    /// <summary>Creates a <see cref="Calendar"/> widget.</summary>
    public static Calendar Calendar(
        DateTime? selectedDate = null,
        Action<DateTime?>? onChanged = null) =>
        new(selectedDate, onChanged);

    /// <summary>Creates a <see cref="Checkbox"/> widget.</summary>
    public static Checkbox Checkbox(
        bool isChecked = false,
        string label = "",
        Action<bool>? onChanged = null) =>
        new(isChecked, label, onChanged);

    /// <summary>Creates a <see cref="Switch"/> widget.</summary>
    public static Switch Switch(
        bool isOn = false,
        string label = "",
        Action<bool>? onChanged = null) =>
        new(isOn, label, onChanged);

    /// <summary>Creates a <see cref="RadioButton"/> widget.</summary>
    public static RadioButton RadioButton(
        bool isSelected = false,
        string label = "",
        string group = "default",
        Action<bool>? onChanged = null) =>
        new(isSelected, label, group, onChanged);

    /// <summary>Creates a <see cref="Slider"/> widget.</summary>
    public static Slider Slider(
        double value = 0,
        double minimum = 0,
        double maximum = 1,
        Action<double>? onChanged = null) =>
        new(value, minimum, maximum, onChanged);

    /// <summary>Creates a <see cref="ProgressBar"/> widget.</summary>
    public static ProgressBar ProgressBar(
        double value = 0,
        double maximum = 100,
        bool isIndeterminate = false) =>
        new(value, maximum, isIndeterminate);

    /// <summary>Creates a <see cref="Divider"/> widget.</summary>
    public static Divider Divider(double thickness = 1) => new(thickness);

    /// <summary>Creates a <see cref="ProgressRing"/> widget.</summary>
    public static ProgressRing ProgressRing(bool isActive = true, double size = 32) =>
        new(isActive, size);

    /// <summary>Creates a <see cref="Card"/> with child widgets.</summary>
    public static Card Card(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Card"/> with a layout modifier.</summary>
    public static Card Card(Modifier modifier, params Widget[] children) => new(modifier, children);

    /// <summary>Creates an <see cref="Image"/> widget.</summary>
    public static Image Image(string source, double width = 0, double height = 0) =>
        new(source, width, height);

    /// <summary>Creates a <see cref="ScrollView"/> with child widgets.</summary>
    public static ScrollView ScrollView(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="ListView"/> with child widgets.</summary>
    public static ListView ListView(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Dialog"/> with child widgets.</summary>
    public static Dialog Dialog(bool isOpen, string title, params Widget[] children) =>
        new(isOpen, title, children);

    /// <summary>Creates an <see cref="Alert"/> widget.</summary>
    public static Alert Alert(string message, string severity = "Info") =>
        new(message, severity);

    /// <summary>Creates a <see cref="Snackbar"/> widget.</summary>
    public static Snackbar Snackbar(string message, bool isVisible = true) =>
        new(message, isVisible);

    /// <summary>Creates a <see cref="Tooltip"/> wrapper.</summary>
    public static Tooltip Tooltip(string message, Widget child) =>
        new(message, child);

    /// <summary>Creates an <see cref="AppBar"/> widget.</summary>
    public static AppBar AppBar(string title) => new(title);

    /// <summary>Creates a <see cref="FloatingActionButton"/> widget.</summary>
    public static FloatingActionButton FloatingActionButton(IconKind icon, Action onClick) =>
        new(icon, onClick);

    /// <summary>Creates a <see cref="Scaffold"/> application shell.</summary>
    public static Scaffold Scaffold(
        Widget body,
        AppBar? appBar = null,
        FloatingActionButton? floatingActionButton = null,
        Widget? bottomBar = null,
        Drawer? drawer = null,
        Dialog? dialog = null,
        Snackbar? snackbar = null,
        BottomSheet? bottomSheet = null) =>
        new(body, appBar, floatingActionButton, bottomBar, drawer, dialog, snackbar, bottomSheet);

    /// <summary>Creates a <see cref="NavigationBar"/> widget.</summary>
    public static NavigationBar NavigationBar(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, onChanged);

    /// <summary>Creates a <see cref="NavigationRail"/> widget.</summary>
    public static NavigationRail NavigationRail(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, onChanged);

    /// <summary>Creates an <see cref="AdaptiveNavigation"/> widget.</summary>
    public static AdaptiveNavigation AdaptiveNavigation(
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, breakpoint, onChanged);

    /// <summary>Creates a <see cref="Drawer"/> widget.</summary>
    public static Drawer Drawer(bool isOpen, params Widget[] children) =>
        new(isOpen, children, null);

    /// <summary>Creates a <see cref="Drawer"/> with close callback.</summary>
    public static Drawer Drawer(
        bool isOpen,
        Action? onClose,
        params Widget[] children) =>
        new(isOpen, children, onClose);

    /// <summary>Creates a <see cref="Dialog"/> with close callback.</summary>
    public static Dialog Dialog(
        bool isOpen,
        string title,
        Action? onClose = null,
        params Widget[] children) =>
        new(isOpen, title, onClose, children);

    /// <summary>Creates a <see cref="BottomSheet"/> with close callback.</summary>
    public static BottomSheet BottomSheet(
        bool isOpen,
        Action? onClose = null,
        params Widget[] children) =>
        new(isOpen, onClose, children);

    /// <summary>Creates an <see cref="ErrorBoundary"/> that catches widget errors.</summary>
    public static ErrorBoundary ErrorBoundary(
        Widget child,
        Widget? fallback = null,
        Action<Exception>? onError = null) =>
        new(child, fallback, onError);

    /// <summary>Creates a <see cref="StatCard"/> widget.</summary>
    public static StatCard StatCard(string label, string value, string change) =>
        new(label, value, change);

    /// <summary>Creates an <see cref="AnimatedWidget"/> wrapper.</summary>
    public static AnimatedWidget Animated(
        Widget child,
        double opacity = 1.0,
        double translateX = 0,
        double translateY = 0,
        double scale = 1.0) =>
        new(child, opacity, translateX, translateY, scale);

    /// <summary>Creates a fade-in animated widget.</summary>
    public static AnimatedWidget FadeIn(Widget child, double progress) =>
        AnimatedWidgets.FadeIn(child, progress);

    /// <summary>Creates a slide-in animated widget.</summary>
    public static AnimatedWidget SlideIn(
        Widget child,
        double progress,
        double fromX = 100,
        double fromY = 0) =>
        AnimatedWidgets.SlideIn(child, progress, fromX, fromY);

    /// <summary>Creates a scale-in animated widget.</summary>
    public static AnimatedWidget ScaleIn(Widget child, double progress) =>
        AnimatedWidgets.ScaleIn(child, progress);
}
