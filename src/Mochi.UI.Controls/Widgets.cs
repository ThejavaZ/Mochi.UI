using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Controls;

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
    // ── Layout ──────────────────────────────────────────────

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

    public static Form Form(FormController? controller = null, params Widget[] children) =>
        new(controller, children);

    public static Container Container(Widget? child = null) => new(child);

    public static Grid Grid(int columns, double spacing = 12, params Widget[] children) =>
        new(columns, spacing, children);

    public static ListTile ListTile(
        Widget title,
        Widget? leading = null,
        Widget? subtitle = null,
        Widget? trailing = null,
        Action? onClick = null) =>
        new(leading, title, subtitle, trailing, onClick);

    // ── Display ─────────────────────────────────────────────

    /// <summary>Creates a <see cref="Text"/> widget.</summary>
    public static Text Text(string value, double fontSize = 24) => new(value, fontSize);

    /// <summary>Creates an <see cref="Icon"/> widget.</summary>
    public static Icon Icon(IconKind kind, double size = 24) => new(kind, size);

    /// <summary>Creates an <see cref="IconButton"/> widget.</summary>
    public static IconButton IconButton(IconKind kind, Action onClick, double size = 40) =>
        new(kind, onClick, size);

    /// <summary>Creates an <see cref="Image"/> widget.</summary>
    public static Image Image(string source, double width = 0, double height = 0) =>
        new(source, width, height);

    /// <summary>Creates a <see cref="Divider"/> widget.</summary>
    public static Divider Divider(double thickness = 1) => new(thickness);

    /// <summary>Creates a <see cref="StatCard"/> widget.</summary>
    public static StatCard StatCard(string label, string value, string change) =>
        new(label, value, change);

    // ── Inputs ──────────────────────────────────────────────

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

    // ── Feedback ────────────────────────────────────────────

    /// <summary>Creates an <see cref="AnimatedContent"/> wrapper.</summary>
    public static AnimatedContent AnimatedContent(
        Widget child,
        NavigationTransition transition = NavigationTransition.None) =>
        new(child, transition);

    /// <summary>Creates a <see cref="ProgressBar"/> widget.</summary>
    public static ProgressBar ProgressBar(
        double value = 0,
        double maximum = 100,
        bool isIndeterminate = false) =>
        new(value, maximum, isIndeterminate);

    /// <summary>Creates a <see cref="ProgressRing"/> widget.</summary>
    public static ProgressRing ProgressRing(bool isActive = true, double size = 32) =>
        new(isActive, size);

    /// <summary>Creates a <see cref="Card"/> with child widgets.</summary>
    public static Card Card(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="Card"/> with a layout modifier.</summary>
    public static Card Card(Modifier modifier, params Widget[] children) => new(modifier, children);

    /// <summary>Creates a <see cref="Dialog"/> with child widgets.</summary>
    public static Dialog Dialog(bool isOpen, string title, params Widget[] children) =>
        new(isOpen, title, children);

    /// <summary>Creates a <see cref="Dialog"/> with close callback.</summary>
    public static Dialog Dialog(
        bool isOpen,
        string title,
        Action? onClose = null,
        params Widget[] children) =>
        new(isOpen, title, onClose, children);

    /// <summary>Creates an <see cref="Alert"/> widget.</summary>
    public static Alert Alert(string message, string severity = "Info") =>
        new(message, severity);

    /// <summary>Creates a <see cref="Snackbar"/> widget.</summary>
    public static Snackbar Snackbar(string message, bool isVisible = true) =>
        new(message, isVisible);

    /// <summary>Creates a <see cref="Tooltip"/> wrapper.</summary>
    public static Tooltip Tooltip(string message, Widget child) =>
        new(message, child);

    /// <summary>Creates a <see cref="BottomSheet"/> with close callback.</summary>
    public static BottomSheet BottomSheet(
        bool isOpen,
        Action? onClose = null,
        params Widget[] children) =>
        new(isOpen, onClose, children);

    /// <summary>Creates a <see cref="ScrollView"/> with child widgets.</summary>
    public static ScrollView ScrollView(params Widget[] children) => new(children);

    /// <summary>Creates a <see cref="ListView"/> with child widgets.</summary>
    public static ListView ListView(params Widget[] children) => new(children);

    // ── Navigation ──────────────────────────────────────────

    /// <summary>Creates an <see cref="AppBar"/> widget.</summary>
    public static AppBar AppBar(string title) => new(title);

    /// <summary>Creates a <see cref="FloatingActionButton"/> widget.</summary>
    public static FloatingActionButton FloatingActionButton(IconKind icon, Action onClick) =>
        new(icon, onClick);

    /// <summary>Creates a <see cref="Scaffold"/> application shell.</summary>
    public static Scaffold Scaffold(
        Widget body,
        AppBar? topBar = null,
        FloatingActionButton? fab = null,
        Widget? bottomBar = null,
        Drawer? sideDrawer = null,
        Dialog? modalDialog = null,
        Snackbar? snackBar = null,
        BottomSheet? sheet = null) =>
        new(body, topBar, fab, bottomBar, sideDrawer, modalDialog, snackBar, sheet);

    /// <summary>Creates a <see cref="NavigationBar"/> widget.</summary>
    public static NavigationBar NavigationBar(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, onChanged);

    public static NavigationBar NavigationBar(
        int selectedIndex,
        Action<int>? onChanged,
        params NavigationItem[] items) =>
        new((IReadOnlyList<NavigationItem>)items, selectedIndex, onChanged);

    /// <summary>Creates a <see cref="NavigationRail"/> widget.</summary>
    public static NavigationRail NavigationRail(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, onChanged);

    public static NavigationRail NavigationRail(
        int selectedIndex,
        Action<int>? onChanged,
        params NavigationItem[] items) =>
        new((IReadOnlyList<NavigationItem>)items, selectedIndex, onChanged);

    /// <summary>Creates an <see cref="AdaptiveNavigation"/> widget.</summary>
    public static AdaptiveNavigation AdaptiveNavigation(
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, breakpoint, onChanged);

    public static AdaptiveNavigation AdaptiveNavigation(
        int selectedIndex,
        double breakpoint,
        Action<int>? onChanged,
        params NavigationItem[] items) =>
        new((IReadOnlyList<NavigationItem>)items, selectedIndex, breakpoint, onChanged);

    /// <summary>Creates a <see cref="Drawer"/> widget.</summary>
    public static Drawer Drawer(bool isOpen, params Widget[] children) =>
        new(isOpen, children, null);

    /// <summary>Creates a <see cref="Drawer"/> with close callback.</summary>
    public static Drawer Drawer(
        bool isOpen,
        Action? onClose,
        params Widget[] children) =>
        new(isOpen, children, onClose);

    // ── Core ────────────────────────────────────────────────

    /// <summary>Creates an <see cref="ErrorBoundary"/> that catches widget errors.</summary>
    public static ErrorBoundary ErrorBoundary(
        Widget child,
        Widget? fallback = null,
        Action<Exception>? onError = null) =>
        new(child, fallback, onError);

    // ── Runtime ────────────────────────────────────────────────

    /// <summary>Hosts a nested <see cref="Component"/> in the widget tree.</summary>
    public static ComponentView ComponentView(Component component) => new(component);

    // ── Animation ───────────────────────────────────────────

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
