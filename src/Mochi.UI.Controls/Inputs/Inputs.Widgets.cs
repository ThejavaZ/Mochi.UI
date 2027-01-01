using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// A clickable button with configurable variant, enabled state, and loading state.
/// </summary>
/// <param name="Label">The button text label.</param>
/// <param name="OnClick">Callback invoked when the button is clicked.</param>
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
public sealed partial record TextField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool IsPassword = false) : Widget;

public enum InputKind
{
    Text,
    Email,
    Phone,
    Number,
    Multiline
}

public partial record TextField
{
    public string Label { get; init; } = "";
    public string HelperText { get; init; } = "";
    public string? ErrorText { get; init; }
    public bool IsRequired { get; init; }
    public bool IsEnabled { get; init; } = true;
    public bool IsReadOnly { get; init; }
    public InputKind InputKind { get; init; } = InputKind.Text;
    public int? MaxLength { get; init; }

    public TextField WithLabel(string label) => this with { Label = label };
    public TextField WithError(string? error) => this with { ErrorText = error };
}

/// <summary>
/// A password input field with optional reveal button.
/// </summary>
public sealed partial record PasswordField(
    string Value = "",
    string Placeholder = "",
    Action<string>? OnChanged = null,
    bool ShowRevealButton = true) : Widget
{
    public string Label { get; init; } = "";
    public string HelperText { get; init; } = "";
    public string? ErrorText { get; init; }
    public bool IsRequired { get; init; }
    public bool IsEnabled { get; init; } = true;
    public IconKind RevealIcon { get; init; } = IconKind.Visibility;

    public PasswordField WithRevealIcon(IconKind icon) => this with { RevealIcon = icon };
}

/// <summary>
/// A dropdown select control.
/// </summary>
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
public sealed record DatePicker(
    DateTime? SelectedDate = null,
    Action<DateTime?>? OnChanged = null) : Widget;

/// <summary>
/// A time picker control.
/// </summary>
public sealed record TimePicker(
    TimeSpan? SelectedTime = null,
    Action<TimeSpan?>? OnChanged = null) : Widget;

/// <summary>
/// A calendar control for date selection.
/// </summary>
public sealed record Calendar(
    DateTime? SelectedDate = null,
    Action<DateTime?>? OnChanged = null) : Widget;

/// <summary>
/// A checkbox control with label.
/// </summary>
public sealed record Checkbox(
    bool IsChecked = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;

/// <summary>
/// A toggle switch control with label.
/// </summary>
public sealed record Switch(
    bool IsOn = false,
    string Label = "",
    Action<bool>? OnChanged = null) : Widget;

/// <summary>
/// A radio button control for single selection within a group.
/// </summary>
public sealed record RadioButton(
    bool IsSelected = false,
    string Label = "",
    string Group = "default",
    Action<bool>? OnChanged = null) : Widget;

/// <summary>
/// A slider control for selecting a numeric value within a range.
/// </summary>
public sealed record Slider(
    double Value = 0,
    double Minimum = 0,
    double Maximum = 1,
    Action<double>? OnChanged = null) : Widget;
