using System.Windows.Input;
using Mochi.UI.MVVM;

namespace Mochi.UI.Tests;

public sealed class GeneratorTests
{
    [Fact]
    public void ObservableProperty_attribute_exists()
    {
        var attribute = typeof(ObservablePropertyAttribute);
        Assert.NotNull(attribute);
    }

    [Fact]
    public void RelayCommand_attribute_exists()
    {
        var attribute = typeof(RelayCommandAttribute);
        Assert.NotNull(attribute);
    }

    [Fact]
    public void Observable_property_notifies_on_change()
    {
        var vm = new TestViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.Name = "Updated";

        Assert.Contains(nameof(TestViewModel.Name), raised);
        Assert.Equal("Updated", vm.Name);
    }

    [Fact]
    public void Observable_property_does_not_raise_on_same_value()
    {
        var vm = new TestViewModel { Name = "Same" };
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.Name = "Same";

        Assert.Empty(raised);
    }

    [Fact]
    public void RelayCommand_executes_action()
    {
        var executed = false;
        var command = new RelayCommand(() => executed = true);

        command.Execute(null);

        Assert.True(executed);
    }

    [Fact]
    public void AsyncRelayCommand_prevents_concurrent_execution()
    {
        var executionCount = 0;
        var command = new AsyncRelayCommand(async () =>
        {
            executionCount++;
            await Task.Delay(50);
        });

        command.Execute(null);
        command.Execute(null); // Should be ignored while first is running

        Assert.Equal(1, executionCount);
    }

    // ── End-to-end source generator tests ─────────────────────

    [Fact]
    public void ObservableProperty_generates_property_with_notification()
    {
        var vm = new AttributeViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.Email = "user@test.com";

        Assert.Equal("user@test.com", vm.Email);
        Assert.Contains(nameof(AttributeViewModel.Email), raised);
    }

    [Fact]
    public void RelayCommand_generates_command_from_sync_method()
    {
        var vm = new AttributeViewModel();

        Assert.NotNull(vm.SaveCommand);
        Assert.IsType<RelayCommand>(vm.SaveCommand);
    }

    [Fact]
    public void RelayCommand_strips_async_suffix_from_command_name()
    {
        var vm = new AttributeViewModel();

        // LoginAsync() must generate LoginCommand (not LoginAsyncCommand)
        Assert.NotNull(vm.LoginCommand);
        Assert.Null(typeof(AttributeViewModel).GetProperty("LoginAsyncCommand"));
        Assert.IsType<AsyncRelayCommand>(vm.LoginCommand);
    }

    [Fact]
    public void RelayCommand_generated_command_executes_method()
    {
        var vm = new AttributeViewModel();

        vm.SaveCommand.Execute(null);

        Assert.True(vm.Saved);
    }

    [Fact]
    public void RelayCommand_generates_for_non_void_sync_methods()
    {
        var vm = new AttributeViewModel();

        Assert.NotNull(vm.CanLoginCommand);
        Assert.IsType<RelayCommand>(vm.CanLoginCommand);
        vm.CanLoginCommand.Execute(null);
        Assert.True(vm.LoginResult);
    }

    private sealed class TestViewModel : ObservableObject
    {
        private string _name = "";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
    }
}

/// <summary>
/// Uses the source generator end-to-end: must stay top-level so the
/// generated partial class matches the namespace-level declaration.
/// </summary>
public partial class AttributeViewModel : ViewModel
{
    [ObservableProperty]
    private string _email = "";

    [ObservableProperty]
    private int _count;

    public bool Saved { get; private set; }
    public bool LoginResult { get; private set; }

    [RelayCommand]
    private void Save() => Saved = true;

    [RelayCommand]
    private bool CanLogin()
    {
        LoginResult = true;
        return LoginResult;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        await Task.Yield();
    }
}
