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
