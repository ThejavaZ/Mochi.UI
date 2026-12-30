using Mochi.UI.Runtime;

namespace Mochi.UI.Tests;

public sealed class FormStateTests
{
    [Fact]
    public void fields_track_dirty_touched_and_validation_errors()
    {
        var form = new FormController();
        var name = form.Field("name", "");
        name.AddValidator(value => string.IsNullOrWhiteSpace(value)
            ? "Name is required."
            : null);

        Assert.False(name.IsTouched);
        Assert.False(name.IsDirty);
        Assert.False(form.Validate());
        Assert.True(name.IsTouched);
        Assert.Equal("Name is required.", form.Error("name"));

        name.SetValue("Javier");
        Assert.True(name.IsDirty);
        Assert.True(form.Validate());
        Assert.Null(name.Error);
    }

    [Fact]
    public async Task async_validation_can_be_cancelled_and_submit_runs_only_when_valid()
    {
        var form = new FormController();
        var email = form.Field("email", "invalid");
        email.AddAsyncValidator(async (value, token) =>
        {
            await Task.Delay(1, token);
            return value.Contains('@') ? null : "Invalid email.";
        });

        var submitted = false;
        Assert.False(await form.SubmitAsync(() =>
        {
            submitted = true;
            return Task.CompletedTask;
        }));
        Assert.False(submitted);

        email.SetValue("user@example.com");
        Assert.True(await form.SubmitAsync(() =>
        {
            submitted = true;
            return Task.CompletedTask;
        }));
        Assert.True(submitted);
    }

    [Fact]
    public void wizard_validates_steps_and_supports_back_navigation()
    {
        var wizard = new FormWizardController(3);

        Assert.False(wizard.Next(() => false));
        Assert.Equal(0, wizard.CurrentStep);
        Assert.True(wizard.Next(() => true));
        Assert.Equal(1, wizard.CurrentStep);
        Assert.True(wizard.Next());
        Assert.Equal(2, wizard.CurrentStep);
        Assert.True(wizard.Next(() => true));
        Assert.True(wizard.IsComplete);
        Assert.True(wizard.Back());
        Assert.Equal(1, wizard.CurrentStep);
        Assert.False(wizard.IsComplete);
    }
}
