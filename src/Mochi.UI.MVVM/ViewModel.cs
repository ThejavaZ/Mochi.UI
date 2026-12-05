namespace Mochi.UI.MVVM;

/// <summary>
/// Base class for ViewModels combining observable properties and commands.
/// </summary>
public abstract class ViewModel : ObservableObject
{
    private bool _isBusy;
    private string? _errorMessage;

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
    /// Executes an async operation with busy state and error handling.
    /// </summary>
    protected async Task ExecuteAsync(Func<Task> operation, string? fallbackError = null)
    {
        if (IsBusy)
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
