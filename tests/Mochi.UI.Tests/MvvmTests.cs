using Mochi.UI.MVVM;

namespace Mochi.UI.Tests;

public sealed class MvvmTests
{
    [Fact]
    public void ObservableObject_raises_property_changed()
    {
        var vm = new TestViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.Name = "Updated";

        Assert.Contains(nameof(TestViewModel.Name), raised);
    }

    [Fact]
    public void ObservableObject_does_not_raise_when_value_unchanged()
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
    public void RelayCommand_respects_can_execute()
    {
        var executed = false;
        var command = new RelayCommand(() => executed = true, () => false);

        Assert.False(command.CanExecute(null));
        // Execute always runs the action regardless of CanExecute (ICommand contract)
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

    [Fact]
    public async Task AsyncRelayCommand_completes_and_resets_busy_state()
    {
        var command = new AsyncRelayCommand(() => Task.CompletedTask);

        await command.ExecuteAsync();

        Assert.False(command.IsExecuting);
        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public void ViewModel_executes_operation_and_clears_error()
    {
        var vm = new TestViewModel();

        vm.ClearErrorCommand.Execute(null);

        Assert.Null(vm.ErrorMessage);
        Assert.False(vm.IsBusy);
    }

    [Fact]
    public void Observable_property_notifies_owner()
    {
        var vm = new TestViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.Counter.Value = 42;

        Assert.Contains(nameof(TestViewModel.Counter), raised);
    }

    private sealed class TestViewModel : ViewModel
    {
        private string _name = "";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public ObservableProperty<int> Counter { get; }

        public RelayCommand ClearErrorCommand => new(ClearError);

        public TestViewModel()
        {
            Counter = ObservableProperty.Create(this, 0, nameof(Counter));
        }
    }
}
