using Mochi.UI.Controls;
using Mochi.UI.Core;

namespace Mochi.UI.Tests;

public sealed class AccessibilityTests
{
    [Fact]
    public void Widget_has_default_accessibility()
    {
        var widget = new Mochi.UI.Controls.Text("Hello");

        Assert.NotNull(widget.Accessibility);
        Assert.Null(widget.Accessibility.SemanticLabel);
        Assert.True(widget.Accessibility.IsFocusable);
    }

    [Fact]
    public void Widget_can_set_semantic_label()
    {
        var widget = new Mochi.UI.Controls.Text("Hello")
            .WithAccessibilityLabel("Greeting message");

        Assert.Equal("Greeting message", widget.Accessibility.SemanticLabel);
    }

    [Fact]
    public void Widget_can_set_hint()
    {
        var widget = new Mochi.UI.Controls.Button("Save", static () => { })
            .WithHint("Saves the document");

        Assert.Equal("Saves the document", widget.Accessibility.Hint);
    }

    [Fact]
    public void Widget_can_be_marked_as_live_region()
    {
        var widget = new Mochi.UI.Controls.Text("Loading...")
            .AsLiveRegion(LivePoliteness.Assertive);

        Assert.True(widget.Accessibility.IsLiveRegion);
        Assert.Equal(LivePoliteness.Assertive, widget.Accessibility.Politeness);
    }

    [Fact]
    public void Widget_accessibility_is_immutable()
    {
        var original = new Mochi.UI.Controls.Text("Hello");
        var modified = original.WithAccessibilityLabel("World");

        Assert.Null(original.Accessibility.SemanticLabel);
        Assert.Equal("World", modified.Accessibility.SemanticLabel);
    }

    [Fact]
    public void FocusManager_registers_and_navigates()
    {
        var manager = new FocusManager();
        var email = new FocusableElement("email", "Email");
        var password = new FocusableElement("password", "Password");
        var submit = new FocusableElement("submit", "Submit");

        manager.Register(email);
        manager.Register(password);
        manager.Register(submit);

        manager.Focus(email);
        Assert.Equal(email, manager.CurrentFocus);

        var next = manager.FocusNext();
        Assert.Equal(password, next);

        next = manager.FocusNext();
        Assert.Equal(submit, next);

        // Wraps around
        next = manager.FocusNext();
        Assert.Equal(email, next);
    }

    [Fact]
    public void FocusManager_focus_previous_wraps()
    {
        var manager = new FocusManager();
        var a = new FocusableElement("a", "A");
        var b = new FocusableElement("b", "B");
        manager.Register(a);
        manager.Register(b);

        manager.Focus(a);
        var previous = manager.FocusPrevious();
        Assert.Equal(b, previous);
    }

    [Fact]
    public void FocusManager_unregister_removes_element()
    {
        var manager = new FocusManager();
        var element = new FocusableElement("test", "Test");
        manager.Register(element);
        manager.Unregister(element);

        manager.FocusNext();
        Assert.Null(manager.CurrentFocus);
    }

    [Fact]
    public void FocusTrap_captures_focus_within_elements()
    {
        var manager = new FocusManager();
        var a = new FocusableElement("a", "A");
        var b = new FocusableElement("b", "B");
        var trap = manager.CreateTrap(a, b);

        trap.Enter();
        Assert.Equal(a, manager.CurrentFocus);

        // Tab wraps within trap
        var next = trap.HandleTab(false);
        Assert.Equal(b, next);

        next = trap.HandleTab(false);
        Assert.Equal(a, next);
    }

    [Fact]
    public void ScreenReader_announces_messages()
    {
        ScreenReader.Drain(); // Clear any existing

        ScreenReader.Announce("Document saved");
        ScreenReader.Announce("Error occurred", LivePoliteness.Assertive);

        var announcements = ScreenReader.Drain();

        Assert.Equal(2, announcements.Count);
        Assert.Equal("Document saved", announcements[0].Message);
        Assert.Equal(LivePoliteness.Assertive, announcements[1].Politeness);
    }

    [Fact]
    public void ScreenReader_drain_clears_queue()
    {
        ScreenReader.Drain();
        ScreenReader.Announce("Test");
        ScreenReader.Drain();

        Assert.Empty(ScreenReader.Drain());
    }

    [Fact]
    public void Accessibility_info_fluent_methods_work()
    {
        var info = new AccessibilityInfo()
            .WithLabel("Save button")
            .WithHint("Click to save")
            .AsLiveRegion();

        Assert.Equal("Save button", info.SemanticLabel);
        Assert.Equal("Click to save", info.Hint);
        Assert.True(info.IsLiveRegion);
    }

    [Fact]
    public void Accessibility_info_not_focusable()
    {
        var info = new AccessibilityInfo().NotFocusable();

        Assert.False(info.IsFocusable);
        Assert.Equal(-1, info.TabIndex);
    }

    [Fact]
    public void Dialog_defaults_to_focus_trap()
    {
        var dialog = new Mochi.UI.Controls.Dialog(true, "Title", new Text("Body"));

        Assert.True(dialog.FocusTrap);
    }

    [Fact]
    public void Dialog_focus_trap_can_be_disabled()
    {
        var dialog = new Mochi.UI.Controls.Dialog(true, "Title", new Text("Body"))
            .WithFocusTrap(false);

        Assert.False(dialog.FocusTrap);
    }
}
