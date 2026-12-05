using Mochi.UI.MVVM;

namespace Mochi.UI.Tests;

public sealed class ValidationTests
{
    [Fact]
    public void Validator_detects_required_fields()
    {
        var validator = new Validator()
            .Required("Name");
        var target = new { Name = "" };

        var result = validator.Validate(target);

        Assert.False(result.IsValid);
        Assert.NotNull(result.GetError("Name"));
    }

    [Fact]
    public void Validator_passes_required_fields()
    {
        var validator = new Validator()
            .Required("Name");
        var target = new { Name = "Javier" };

        var result = validator.Validate(target);

        Assert.True(result.IsValid);
        Assert.Null(result.GetError("Name"));
    }

    [Fact]
    public void Validator_detects_invalid_email()
    {
        var validator = new Validator()
            .Email("Email");
        var target = new { Email = "not-an-email" };

        var result = validator.Validate(target);

        Assert.False(result.IsValid);
        Assert.NotNull(result.GetError("Email"));
    }

    [Fact]
    public void Validator_passes_valid_email()
    {
        var validator = new Validator()
            .Email("Email");
        var target = new { Email = "test@example.com" };

        var result = validator.Validate(target);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_detects_max_length()
    {
        var validator = new Validator()
            .MaxLength("Name", 5);
        var target = new { Name = "Too long name" };

        var result = validator.Validate(target);

        Assert.False(result.IsValid);
        Assert.NotNull(result.GetError("Name"));
    }

    [Fact]
    public void Validator_multiple_rules()
    {
        var validator = new Validator()
            .Required("Email")
            .Email("Email")
            .Required("Password");
        var target = new { Email = "", Password = "" };

        var result = validator.Validate(target);

        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Validator_validate_single_property()
    {
        var validator = new Validator()
            .Required("Email")
            .Required("Password");
        var target = new { Email = "test@test.com", Password = "" };

        var result = validator.ValidateProperty(target, "Email");

        Assert.True(result.IsValid);
        Assert.Null(result.GetError("Email"));
    }

    [Fact]
    public void ViewModel_validation_updates_is_valid()
    {
        var vm = new TestViewModel();

        Assert.True(vm.IsValid);
        vm.Name = "";
        vm.ValidateViewModel();

        Assert.False(vm.IsValid);
        Assert.NotNull(vm.GetError(nameof(vm.Name)));
    }

    [Fact]
    public void ViewModel_validation_passes_when_valid()
    {
        var vm = new TestViewModel { Name = "Javier" };
        vm.ValidateViewModel();

        Assert.True(vm.IsValid);
        Assert.Null(vm.GetError(nameof(vm.Name)));
    }

    private sealed class TestViewModel : ViewModel
    {
        private string _name = "Initial";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        protected override Validator? Validator { get; } = new Validator()
            .Required(nameof(Name));

        public void ValidateViewModel() => Validate();
    }
}
