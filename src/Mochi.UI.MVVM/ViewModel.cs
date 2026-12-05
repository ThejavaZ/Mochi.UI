namespace Mochi.UI.MVVM;

/// <summary>
/// Base class for ViewModels combining observable properties, commands, and validation.
/// </summary>
public abstract class ViewModel : ObservableObject
{
    private bool _isBusy;
    private string? _errorMessage;
    private ValidationResult _validationResult = ValidationResult.Valid;

    /// <summary>
    /// Indicates whether an async operation is in progress.
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        protected set => SetProperty(ref _isBusy, value);
    }

    /// <summary>
    /// Error message to display in the UI, or null if no error.
    /// </summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        protected set => SetProperty(ref _errorMessage, value);
    }

    /// <summary>
    /// Current validation result.
    /// </summary>
    public ValidationResult ValidationResult
    {
        get => _validationResult;
        private set => SetProperty(ref _validationResult, value);
    }

    /// <summary>
    /// Whether the ViewModel is valid.
    /// </summary>
    public bool IsValid => ValidationResult.IsValid;

    /// <summary>
    /// Validator instance. Override to configure validation rules.
    /// </summary>
    protected virtual Validator? Validator => null;

    /// <summary>
    /// Clears the error message.
    /// </summary>
    protected void ClearError() =>
        ErrorMessage = null;

    /// <summary>
    /// Sets an error message.
    /// </summary>
    protected void SetError(string message) =>
        ErrorMessage = message;

    /// <summary>
    /// Clears validation errors.
    /// </summary>
    protected void ClearValidation() =>
        ValidationResult = ValidationResult.Valid;

    /// <summary>
    /// Validates all properties and updates ValidationResult.
    /// Returns true if valid.
    /// </summary>
    protected bool Validate()
    {
        if (Validator is null)
        {
            ValidationResult = ValidationResult.Valid;
            return true;
        }

        ValidationResult = Validator.Validate(this);
        return IsValid;
    }

    /// <summary>
    /// Validates a single property.
    /// Returns true if valid.
    /// </summary>
    protected bool ValidateProperty(string propertyName)
    {
        if (Validator is null)
        {
            return true;
        }

        ValidationResult = Validator.ValidateProperty(this, propertyName);
        return ValidationResult.GetError(propertyName) is null;
    }

    /// <summary>
    /// Gets the error message for a property, or null.
    /// </summary>
    public string? GetError(string propertyName) =>
        ValidationResult.GetError(propertyName);

    /// <summary>
    /// Executes an async operation with validation, busy state, and error handling.
    /// </summary>
    protected async Task ExecuteAsync(
        Func<Task> operation,
        string? fallbackError = null)
    {
        if (IsBusy)
        {
            return;
        }

        if (!Validate())
        {
            return;
        }

        IsBusy = true;
        ClearError();

        try
        {
            await operation();
        }
        catch (Exception exception)
        {
            SetError(fallbackError ?? exception.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
