using Mochi.UI.MVVM;

namespace Mochi.UI.Tests;

public sealed class BindingTests
{
    [Fact]
    public void One_way_binding_reads_value()
    {
        var vm = new TestViewModel { Name = "Javier" };
        var binding = MvvmBinding.OneWay<string>(vm, nameof(vm.Name));

        Assert.Equal("Javier", binding.Value);
    }

    [Fact]
    public void One_way_binding_notifies_on_change()
    {
        var vm = new TestViewModel { Name = "Initial" };
        var notified = false;
        var binding = MvvmBinding.OneWay<string>(
            vm,
            nameof(vm.Name),
            () => notified = true);

        vm.Name = "Updated";

        Assert.True(notified);
    }

    [Fact]
    public void One_way_binding_does_not_notify_for_other_properties()
    {
        var vm = new TestViewModel();
        var notified = false;
        var binding = MvvmBinding.OneWay<string>(
            vm,
            nameof(vm.Name),
            () => notified = true);

        vm.Other = "something";

        Assert.False(notified);
    }

    [Fact]
    public void Two_way_binding_reads_and_writes()
    {
        var vm = new TestViewModel { Name = "Read" };
        var binding = MvvmBinding.TwoWay<string>(vm, nameof(vm.Name));

        Assert.Equal("Read", binding.Value);
        binding.Value = "Written";

        Assert.Equal("Written", vm.Name);
    }

    [Fact]
    public void Binding_dispose_stops_notifications()
    {
        var vm = new TestViewModel { Name = "Initial" };
        var notified = false;
        var binding = MvvmBinding.OneWay<string>(
            vm,
            nameof(vm.Name),
            () => notified = true);

        binding.Dispose();
        vm.Name = "Updated";

        Assert.False(notified);
    }

    [Fact]
    public void Binding_returns_default_for_missing_property()
    {
        var vm = new TestViewModel();
        var binding = MvvmBinding.OneWay<string>(vm, "NonExistent");

        Assert.Null(binding.Value);
    }

    private sealed class TestViewModel : ObservableObject
    {
        private string _name = "";
        private string _other = "";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Other
        {
            get => _other;
            set => SetProperty(ref _other, value);
        }
    }
}
