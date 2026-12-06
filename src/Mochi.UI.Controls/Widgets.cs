using Mochi.UI.Core;

namespace Mochi.UI.Controls;

public enum FontWeight
{
    Normal,
    Bold,
    Light,
    Medium,
    SemiBold,
    ExtraBold
}

public enum FontSlant
{
    Normal,
    Italic,
    Oblique
}

public enum TextOverflow
{
    Clip,
    Ellipsis,
    Visible
}

public sealed record Text(string Value, double FontSize = 24) : Widget
{
    public FontWeight Weight { get; init; } = FontWeight.Normal;
    public FontSlant Slant { get; init; } = FontSlant.Normal;
    public UiColor? TextColor { get; init; }
    public TextOverflow Overflow { get; init; } = TextOverflow.Clip;
    public int? MaxLines { get; init; }

    public Text WithFontSize(double size) =>
        this with { FontSize = size };

    public Text WithWeight(FontWeight weight) =>
        this with { Weight = weight };

    public Text WithSlant(FontSlant slant) =>
        this with { Slant = slant };

    public Text WithTextColor(UiColor color) =>
        this with { TextColor = color };

    public Text WithOverflow(TextOverflow overflow) =>
        this with { Overflow = overflow };

    public Text WithMaxLines(int lines) =>
        this with { MaxLines = lines };
}

public enum IconKind
{
    Add,
    Close,
    Menu,
    Settings,
    Visibility,
    VisibilityOff,
    Home,
    Search,
    ArrowBack,
    More
}

public sealed record Icon(IconKind Kind, double Size = 24) : Widget;

public sealed record IconButton(
    IconKind Kind,
    Action OnClick,
    double Size = 40) : Widget;

public sealed record AnimatedContent(
    Widget Child,
    NavigationTransition Transition = NavigationTransition.None) : Widget
{
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}

public sealed record Column(IReadOnlyList<Widget> Children) : Widget
{
    public Column(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public Column(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Row(IReadOnlyList<Widget> Children) : Widget
{
    public Row(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public Row(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Box(IReadOnlyList<Widget> Children) : Widget
{
    public Box(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public Box(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Stack(IReadOnlyList<Widget> Children) : Widget
{
    public Stack(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public Stack(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Spacer(double Width = 0, double Height = 0) : Widget;

public enum ButtonVariant
{
    Primary,
    Secondary,
    Danger,
    Ghost
}

public sealed record Button(string Label, Action OnClick) : Widget
{
    public ButtonVariant Variant { get; init; } = ButtonVariant.Primary;
    public bool IsEnabled { get; init; } = true;
    public bool IsLoading { get; init; } = false;

    public Button(Modifier modifier, string label, Action onClick) : this(label, onClick)
    {
        Layout = modifier;
    }

    public Button WithVariant(ButtonVariant variant) =>
        this with { Variant = variant };

    public Button WithEnabled(bool enabled) =>
        this with { IsEnabled = enabled };

    public Button WithLoading(bool loading) =>
        this with { IsLoading = loading };
}

public sealed record TextField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool IsPassword = false) : Widget;

public sealed record PasswordField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool ShowRevealButton = true) : Widget;

public sealed record Select(
    IReadOnlyList<string> Options,
    int SelectedIndex = -1,
    Action<int>? OnChanged = null) : Widget
{
    public Select(
        int selectedIndex = -1,
        Action<int>? onChanged = null,
        params string[] options) :
        this((IReadOnlyList<string>)options, selectedIndex, onChanged) { }
}

public sealed record DatePicker(
    DateTime? SelectedDate = null,
    Action<DateTime?>? OnChanged = null) : Widget;

public sealed record TimePicker(
    TimeSpan? SelectedTime = null,
    Action<TimeSpan?>? OnChanged = null) : Widget;

public sealed record Calendar(
    DateTime? SelectedDate = null,
    Action<DateTime?>? OnChanged = null) : Widget;

public sealed record Checkbox(
    bool IsChecked = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;

public sealed record Switch(
    bool IsOn = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;

public sealed record RadioButton(
    bool IsSelected = false,
    string Label = "",
    string Group = "default",
    Action<bool>? OnChanged = null) : Widget;

public sealed record Slider(
    double Value = 0,
    double Minimum = 0,
    double Maximum = 1,
    Action<double>? OnChanged = null) : Widget;

public sealed record ProgressBar(
    double Value = 0,
    double Maximum = 100,
    bool IsIndeterminate = false) : Widget;

public sealed record ProgressRing(bool IsActive = true, double Size = 32) : Widget;

public sealed record Divider(double Thickness = 1) : Widget;

public sealed record Card(IReadOnlyList<Widget> Children) : Widget
{
    public Card(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public Card(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Image(string Source, double Width = 0, double Height = 0) : Widget;

public sealed record ScrollView(IReadOnlyList<Widget> Children) : Widget
{
    public ScrollView(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record ListView(IReadOnlyList<Widget> Children) : Widget
{
    public ListView(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Dialog(
    bool IsOpen,
    string Title,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    public Dialog(
        bool isOpen,
        string title,
        Action? onClose,
        params Widget[] children) :
        this(isOpen, title, (IReadOnlyList<Widget>)children, onClose) { }

    public Dialog(bool isOpen, string title, params Widget[] children) :
        this(isOpen, title, (IReadOnlyList<Widget>)children, null) { }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Alert(string Message, string Severity = "Info") : Widget;

public sealed record Snackbar(string Message, bool IsVisible = true) : Widget;

public sealed record BottomSheet(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    public BottomSheet(bool isOpen, Action? onClose, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, onClose) { }

    public BottomSheet(bool isOpen, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, null) { }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

public sealed record Tooltip(string Message, Widget Child) : Widget
{
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}

public sealed record AppBar(string Title) : Widget
{
    public Widget? Leading { get; init; }
    public IReadOnlyList<Widget> Actions { get; init; } = [];
    public bool CenterTitle { get; init; } = false;
    public bool ShowBackButton { get; init; } = false;
    public Action? OnBack { get; init; }

    public AppBar WithLeading(Widget leading) =>
        this with { Leading = leading };

    public AppBar WithActions(params Widget[] actions) =>
        this with { Actions = actions };

    public AppBar WithCenterTitle(bool center = true) =>
        this with { CenterTitle = center };

    public AppBar WithBackButton(Action onBack) =>
        this with { ShowBackButton = true, OnBack = onBack };
}

public sealed record FloatingActionButton(IconKind Icon, Action OnClick) : Widget;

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
    public const int MaxItems = 5;
}

public sealed record NavigationBar(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget
{
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    public NavigationBar(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, onChanged) { }
}

public sealed record NavigationRail(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget
{
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    public NavigationRail(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, onChanged) { }
}

public sealed record AdaptiveNavigation(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    double Breakpoint = 700,
    Action<int>? OnChanged = null) : Widget
{
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    public AdaptiveNavigation(
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, breakpoint, onChanged) { }
}

public sealed record Drawer(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    public Drawer(bool isOpen, Action? onClose, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, onClose) { }

    public Drawer(bool isOpen, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, null) { }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>Declarative factories for creating Mochi widgets without constructor noise.</summary>
public static class Widgets
{
    public static Column Column(params Widget[] children) => new(children);

    public static Column Column(Modifier modifier, params Widget[] children) => new(modifier, children);

    public static Row Row(params Widget[] children) => new(children);

    public static Row Row(Modifier modifier, params Widget[] children) => new(modifier, children);

    public static Box Box(params Widget[] children) => new(children);

    public static Box Box(Modifier modifier, params Widget[] children) => new(modifier, children);

    public static Stack Stack(params Widget[] children) => new(children);

    public static Stack Stack(Modifier modifier, params Widget[] children) => new(modifier, children);

    public static Spacer Spacer(double width = 0, double height = 0) => new(width, height);

    public static Text Text(string value, double fontSize = 24) => new(value, fontSize);

    public static Icon Icon(IconKind kind, double size = 24) => new(kind, size);

    public static IconButton IconButton(
        IconKind kind,
        Action onClick,
        double size = 40) =>
        new(kind, onClick, size);

    public static AnimatedContent AnimatedContent(
        Widget child,
        NavigationTransition transition = NavigationTransition.None) =>
        new(child, transition);

    public static Button Button(string label, Action onClick) => new(label, onClick);

    public static Button Button(Modifier modifier, string label, Action onClick) => new(modifier, label, onClick);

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

    public static TextField TextField(
        string value = "",
        string placeholder = "",
        Action<string>? onChanged = null,
        bool isPassword = false) =>
        new(value, placeholder, onChanged, isPassword);

    public static PasswordField PasswordField(
        string value = "",
        string placeholder = "",
        Action<string>? onChanged = null,
        bool showRevealButton = true) =>
        new(value, placeholder, onChanged, showRevealButton);

    public static Select Select(
        int selectedIndex = -1,
        Action<int>? onChanged = null,
        params string[] options) =>
        new(options, selectedIndex, onChanged);

    public static DatePicker DatePicker(
        DateTime? selectedDate = null,
        Action<DateTime?>? onChanged = null) =>
        new(selectedDate, onChanged);

    public static TimePicker TimePicker(
        TimeSpan? selectedTime = null,
        Action<TimeSpan?>? onChanged = null) =>
        new(selectedTime, onChanged);

    public static Calendar Calendar(
        DateTime? selectedDate = null,
        Action<DateTime?>? onChanged = null) =>
        new(selectedDate, onChanged);

    public static Checkbox Checkbox(
        bool isChecked = false,
        string label = "",
        Action<bool>? onChanged = null) =>
        new(isChecked, label, onChanged);

    public static Switch Switch(
        bool isOn = false,
        string label = "",
        Action<bool>? onChanged = null) =>
        new(isOn, label, onChanged);

    public static RadioButton RadioButton(
        bool isSelected = false,
        string label = "",
        string group = "default",
        Action<bool>? onChanged = null) =>
        new(isSelected, label, group, onChanged);

    public static Slider Slider(
        double value = 0,
        double minimum = 0,
        double maximum = 1,
        Action<double>? onChanged = null) =>
        new(value, minimum, maximum, onChanged);

    public static ProgressBar ProgressBar(
        double value = 0,
        double maximum = 100,
        bool isIndeterminate = false) =>
        new(value, maximum, isIndeterminate);

    public static Divider Divider(double thickness = 1) => new(thickness);

    public static ProgressRing ProgressRing(bool isActive = true, double size = 32) =>
        new(isActive, size);

    public static Card Card(params Widget[] children) => new(children);

    public static Card Card(Modifier modifier, params Widget[] children) => new(modifier, children);

    public static Image Image(string source, double width = 0, double height = 0) =>
        new(source, width, height);

    public static ScrollView ScrollView(params Widget[] children) => new(children);

    public static ListView ListView(params Widget[] children) => new(children);

    public static Dialog Dialog(bool isOpen, string title, params Widget[] children) =>
        new(isOpen, title, children);

    public static Alert Alert(string message, string severity = "Info") =>
        new(message, severity);

    public static Snackbar Snackbar(string message, bool isVisible = true) =>
        new(message, isVisible);

    public static Tooltip Tooltip(string message, Widget child) =>
        new(message, child);

    public static AppBar AppBar(string title) => new(title);

    public static FloatingActionButton FloatingActionButton(
        IconKind icon,
        Action onClick) =>
        new(icon, onClick);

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

    public static NavigationBar NavigationBar(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, onChanged);

    public static NavigationRail NavigationRail(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, onChanged);

    public static AdaptiveNavigation AdaptiveNavigation(
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null,
        params string[] items) =>
        new(items, selectedIndex, breakpoint, onChanged);

    public static Drawer Drawer(bool isOpen, params Widget[] children) =>
        new(isOpen, children, null);

    public static Drawer Drawer(
        bool isOpen,
        Action? onClose,
        params Widget[] children) =>
        new(isOpen, children, onClose);

    public static Dialog Dialog(
        bool isOpen,
        string title,
        Action? onClose = null,
        params Widget[] children) =>
        new(isOpen, title, onClose, children);

    public static BottomSheet BottomSheet(
        bool isOpen,
        Action? onClose = null,
        params Widget[] children) =>
        new(isOpen, onClose, children);
}
