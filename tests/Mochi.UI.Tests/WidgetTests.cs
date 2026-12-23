using Mochi.UI.Controls;
using Mochi.UI.Core;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class WidgetTests
{
    [Fact]
    public void Default_theme_provides_visible_design_tokens()
    {
        var theme = ThemeData.Default;

        Assert.NotEqual(theme.Surface, theme.Text);
        Assert.NotEqual(theme.Background, theme.Surface);
        Assert.NotEqual(default, theme.Primary);
        Assert.True(ThemeData.Dark.IsDark);
        Assert.NotEqual(ThemeData.Dark.Background, ThemeData.Dark.Surface);
    }

    [Fact]
    public void Column_preserves_children_in_declaration_order()
    {
        var first = Text("First");
        var second = Button("Second", static () => { });

        var column = Column(first, second);

        Assert.Equal([first, second], column.Children);
        Assert.Equal([first, second], column.GetChildren());
    }

    [Fact]
    public void Layout_widgets_expose_their_children()
    {
        var children = new Widget[] { Text("One"), Text("Two") };

        Assert.Equal(children, Row(children).GetChildren());
        Assert.Equal(children, Box(children).GetChildren());
        Assert.Equal(children, Stack(children).GetChildren());
    }

    [Fact]
    public void TextField_carries_value_placeholder_and_change_handler()
    {
        var changed = string.Empty;
        var field = TextField("initial", "Email", value => changed = value, isPassword: true);

        field.OnChanged!("updated");

        Assert.Equal("initial", field.Value);
        Assert.Equal("Email", field.Placeholder);
        Assert.True(field.IsPassword);
        Assert.Equal("updated", changed);
    }

    [Fact]
    public void Checkbox_and_switch_carry_controlled_values()
    {
        var checkbox = Checkbox(true, "Terms");
        var @switch = Switch(false, "Notifications");

        Assert.True(checkbox.IsChecked);
        Assert.Equal("Terms", checkbox.Label);
        Assert.False(@switch.IsOn);
        Assert.Equal("Notifications", @switch.Label);
    }

    [Fact]
    public void RadioButton_and_slider_carry_configuration()
    {
        var radio = RadioButton(true, "Personal", "account");
        var slider = Slider(50, 0, 100);

        Assert.True(radio.IsSelected);
        Assert.Equal("account", radio.Group);
        Assert.Equal(50, slider.Value);
        Assert.Equal(100, slider.Maximum);
    }

    [Fact]
    public void ProgressBar_and_card_preserve_configuration()
    {
        var progress = ProgressBar(65, 100);
        var card = Card(Text("Content"));

        Assert.Equal(65, progress.Value);
        Assert.Equal(100, progress.Maximum);
        Assert.Single(card.GetChildren());
    }

    [Fact]
    public void Image_and_collection_widgets_preserve_content()
    {
        var image = Image("avatar.png", 120, 80);
        var children = new Widget[] { Text("One"), Text("Two") };

        Assert.Equal("avatar.png", image.Source);
        Assert.Equal(120, image.Width);
        Assert.Equal(children, ScrollView(children).GetChildren());
        Assert.Equal(children, ListView(children).GetChildren());
    }

    [Fact]
    public void Feedback_widgets_preserve_visibility_and_content()
    {
        var dialog = Dialog(false, "Confirm", Text("Body"));
        var alert = Alert("Saved", "Success");
        var snackbar = Snackbar("Done", false);

        Assert.False(dialog.IsOpen);
        Assert.Single(dialog.GetChildren());
        Assert.Equal("Success", alert.Severity);
        Assert.False(snackbar.IsVisible);
    }

    [Fact]
    public void ProgressRing_and_tooltip_preserve_configuration()
    {
        var ring = ProgressRing(true, 24);
        var tooltip = Tooltip("Help", Text("Target"));

        Assert.True(ring.IsActive);
        Assert.Equal(24, ring.Size);
        Assert.Equal("Help", tooltip.Message);
        Assert.Single(tooltip.GetChildren());
    }

    [Fact]
    public void Advanced_input_widgets_preserve_values()
    {
        var date = DateTime.Today;
        var time = TimeSpan.FromHours(9);
        var password = PasswordField("secret", "Password");
        var select = Select(1, null, "One", "Two");
        var datePicker = DatePicker(date);
        var timePicker = TimePicker(time);
        var calendar = Calendar(date);

        Assert.Equal("secret", password.Value);
        Assert.True(password.ShowRevealButton);
        Assert.Equal(1, select.SelectedIndex);
        Assert.Equal(2, select.Options.Count);
        Assert.Equal(date, datePicker.SelectedDate);
        Assert.Equal(time, timePicker.SelectedTime);
        Assert.Equal(date, calendar.SelectedDate);
    }

    [Fact]
    public void Scaffold_exposes_its_application_shell_slots()
    {
        var scaffold = Scaffold(
            Text("Body"),
            AppBar("Home"),
            FloatingActionButton(IconKind.Add, static () => { }),
            Text("Bottom"));

        Assert.Equal(4, scaffold.GetChildren().Count);
        Assert.Equal("Home", scaffold.TopBar!.Title);
        Assert.Equal(IconKind.Add, scaffold.Fab!.Icon);
    }

    [Fact]
    public void Scaffold_can_expose_a_side_drawer_slot()
    {
        var scaffold = Scaffold(
            Text("Body"),
            sideDrawer: Drawer(true, Text("Menu")));

        Assert.Equal(2, scaffold.GetChildren().Count);
        Assert.Same(scaffold.SideDrawer, scaffold.GetChildren()[1]);
    }

    [Fact]
    public void Scaffold_can_expose_a_modal_dialog_slot()
    {
        var dialog = Dialog(true, "Confirm", static () => { }, Text("Body"));
        var scaffold = Scaffold(Text("Body"), modalDialog: dialog);

        Assert.Same(dialog, scaffold.ModalDialog);
        Assert.Contains(dialog, scaffold.GetChildren());
    }

    [Fact]
    public void Scaffold_can_expose_a_snackbar_overlay_slot()
    {
        var snackbar = Snackbar("Saved", true);
        var scaffold = Scaffold(Text("Body"), snackBar: snackbar);

        Assert.Same(snackbar, scaffold.SnackBar);
        Assert.Contains(snackbar, scaffold.GetChildren());
    }

    [Fact]
    public void Scaffold_can_expose_a_bottom_sheet_slot()
    {
        var sheet = BottomSheet(true, static () => { }, Text("Sheet"));
        var scaffold = Scaffold(Text("Body"), sheet: sheet);

        Assert.Same(sheet, scaffold.Sheet);
        Assert.Contains(sheet, scaffold.GetChildren());
    }

    [Fact]
    public void Navigation_widgets_preserve_items_and_selection()
    {
        var bar = NavigationBar(1, null, "Home", "Settings");
        var rail = NavigationRail(0, null, "Home", "Settings");

        Assert.Equal(2, bar.Items.Count);
        Assert.Equal(1, bar.SelectedIndex);
        Assert.Equal(2, rail.Items.Count);
        Assert.Equal(0, rail.SelectedIndex);
    }

    [Fact]
    public void Adaptive_navigation_preserves_breakpoint()
    {
        var navigation = AdaptiveNavigation(1, 800, null, "Home", "Settings");

        Assert.Equal(2, navigation.Items.Count);
        Assert.Equal(800, navigation.Breakpoint);
        Assert.Equal(1, navigation.SelectedIndex);
    }

    [Fact]
    public void NavigationBar_limits_items_to_five()
    {
        var bar = NavigationBar(
            0, null,
            "Home", "Search", "Cart", "Profile", "Settings", "Extra");

        Assert.Equal(6, bar.Items.Count);
        Assert.Equal(5, bar.EffectiveItems.Count);
    }

    [Fact]
    public void NavigationBar_keeps_five_or_fewer_items()
    {
        var bar = NavigationBar(0, null, "Home", "Search", "Cart");

        Assert.Equal(3, bar.EffectiveItems.Count);
    }

    [Fact]
    public void NavigationRail_limits_items_to_five()
    {
        var rail = NavigationRail(
            0, null,
            "Home", "Search", "Cart", "Profile", "Settings", "Extra");

        Assert.Equal(5, rail.EffectiveItems.Count);
    }

    [Fact]
    public void AdaptiveNavigation_limits_items_to_five()
    {
        var nav = AdaptiveNavigation(
            0, 700, null,
            "Home", "Search", "Cart", "Profile", "Settings", "Extra");

        Assert.Equal(5, nav.EffectiveItems.Count);
    }

    [Fact]
    public void Drawer_preserves_visibility_and_children()
    {
        var drawer = Drawer(true, static () => { }, Text("Menu"), Text("Settings"));

        Assert.True(drawer.IsOpen);
        Assert.Equal(2, drawer.GetChildren().Count);
        Assert.NotNull(drawer.OnClose);
    }

    [Fact]
    public void Window_options_have_safe_defaults_and_are_configurable()
    {
        var options = new WindowOptions
        {
            Title = "Dashboard",
            Width = 900,
            CanResize = false
        };

        Assert.Equal("Dashboard", options.Title);
        Assert.Equal(900, options.Width);
        Assert.False(options.CanResize);
        Assert.True(options.MinWidth > 0);
    }

    [Fact]
    public void Icon_widgets_preserve_kind_and_actions()
    {
        var clicked = false;
        var icon = Icon(IconKind.Settings, 20);
        var button = IconButton(IconKind.Add, () => clicked = true);

        button.OnClick();

        Assert.Equal(IconKind.Settings, icon.Kind);
        Assert.Equal(20, icon.Size);
        Assert.True(clicked);
    }

    [Fact]
    public void Button_defaults_to_primary_variant()
    {
        var button = Button("Click", static () => { });

        Assert.Equal(ButtonVariant.Primary, button.Variant);
        Assert.True(button.IsEnabled);
        Assert.False(button.IsLoading);
    }

    [Fact]
    public void Button_variant_can_be_changed()
    {
        var button = Button("Delete", static () => { })
            .WithVariant(ButtonVariant.Danger);

        Assert.Equal(ButtonVariant.Danger, button.Variant);
    }

    [Fact]
    public void Button_enabled_state_can_be_changed()
    {
        var button = Button("Save", static () => { })
            .WithEnabled(false);

        Assert.False(button.IsEnabled);
    }

    [Fact]
    public void Button_loading_state_can_be_changed()
    {
        var button = Button("Submit", static () => { })
            .WithLoading(true);

        Assert.True(button.IsLoading);
    }

    [Fact]
    public void Button_factory_supports_all_options()
    {
        var button = Button(
            "Save",
            static () => { },
            variant: ButtonVariant.Secondary,
            isEnabled: false,
            isLoading: true);

        Assert.Equal(ButtonVariant.Secondary, button.Variant);
        Assert.False(button.IsEnabled);
        Assert.True(button.IsLoading);
    }

    [Fact]
    public void Button_with_modifier_preserves_variant()
    {
        var button = Button(
            Modifier.Empty.Width(200),
            "Save",
            static () => { })
            .WithVariant(ButtonVariant.Danger);

        Assert.Equal(ButtonVariant.Danger, button.Variant);
        Assert.Equal(200, button.Layout.FixedWidth);
    }

    [Fact]
    public void Text_defaults_to_normal_style()
    {
        var text = Text("Hello");

        Assert.Equal(FontWeight.Normal, text.Weight);
        Assert.Equal(FontSlant.Normal, text.Slant);
        Assert.Null(text.TextColor);
        Assert.Equal(TextOverflow.Visible, text.Overflow);
        Assert.Null(text.MaxLines);
    }

    [Fact]
    public void Text_fluent_methods_work()
    {
        var text = Text("Hello")
            .WithFontSize(28)
            .WithWeight(FontWeight.Bold)
            .WithSlant(FontSlant.Italic)
            .WithTextColor(new UiColor(255, 0, 0))
            .WithOverflow(TextOverflow.Ellipsis)
            .WithMaxLines(3);

        Assert.Equal(28, text.FontSize);
        Assert.Equal(FontWeight.Bold, text.Weight);
        Assert.Equal(FontSlant.Italic, text.Slant);
        Assert.Equal(new UiColor(255, 0, 0), text.TextColor);
        Assert.Equal(TextOverflow.Ellipsis, text.Overflow);
        Assert.Equal(3, text.MaxLines);
    }

    [Fact]
    public void Text_fluent_methods_are_immutable()
    {
        var original = Text("Hello");
        var modified = original.WithWeight(FontWeight.Bold);

        Assert.Equal(FontWeight.Normal, original.Weight);
        Assert.Equal(FontWeight.Bold, modified.Weight);
    }
}
