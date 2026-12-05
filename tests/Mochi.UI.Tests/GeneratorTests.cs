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
    public void Manual_observable_property_works()
    {
        var vm = new ManualViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.Name = "Updated";

        Assert.Contains(nameof(ManualViewModel.Name), raised);
        Assert.Equal("Updated", vm.Name);
    }

    [Fact]
    public void Manual_relay_command_works()
    {
        var vm = new ManualViewModel();
        var executed = false;
        vm.TestCommand = new RelayCommand(() => executed = true);

        vm.TestCommand.Execute(null);

        Assert.True(executed);
    }

    private sealed class ManualViewModel : ObservableObject
    {
        private string _name = "";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public ICommand TestCommand { get; set; } = null!;
    }
}
