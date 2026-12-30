namespace Mochi.UI.Runtime;

/// <summary>State and validation for one form field.</summary>
public sealed class FormField<T>
{
    private readonly List<Func<T, string?>> _validators = [];
    private readonly List<Func<T, CancellationToken, Task<string?>>> _asyncValidators = [];
    private T _value;

    internal FormField(string name, T initialValue)
    {
        Name = name;
        _value = initialValue;
    }

    public string Name { get; }
    public T Value => _value;
    public string? Error { get; private set; }
    public bool IsTouched { get; private set; }
    public bool IsDirty { get; private set; }
    public bool IsValid => Error is null;

    public event Action? Changed;

    public FormField<T> AddValidator(Func<T, string?> validator)
    {
        _validators.Add(validator);
        return this;
    }

    public FormField<T> AddAsyncValidator(
        Func<T, CancellationToken, Task<string?>> validator)
    {
        _asyncValidators.Add(validator);
        return this;
    }

    public void SetValue(T value)
    {
        if (EqualityComparer<T>.Default.Equals(_value, value))
        {
            return;
        }

        _value = value;
        IsDirty = true;
        Changed?.Invoke();
    }

    public string? Validate()
    {
        IsTouched = true;
        Error = _validators
            .Select(validator => validator(_value))
            .FirstOrDefault(message => message is not null);
        Changed?.Invoke();
        return Error;
    }

    internal async Task<string?> ValidateAsync(CancellationToken cancellationToken)
    {
        Validate();
        if (Error is not null)
        {
            return Error;
        }

        foreach (var validator in _asyncValidators)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Error = await validator(_value, cancellationToken);
            if (Error is not null)
            {
                Changed?.Invoke();
                return Error;
            }
        }

        Changed?.Invoke();
        return Error;
    }
}

/// <summary>Coordinates field values, validation and form submission.</summary>
public sealed class FormController
{
    private readonly Dictionary<string, object> _fields = [];
    private CancellationTokenSource? _validationCancellation;

    public bool IsSubmitting { get; private set; }
    public bool IsValid => _fields.Values.All(entry => GetErrorFromField(entry) is null);

    public FormField<T> Field<T>(string name, T initialValue = default!)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (_fields.TryGetValue(name, out var existing))
        {
            return existing as FormField<T> ??
                throw new InvalidOperationException(
                    $"Form field '{name}' was registered with a different type.");
        }

        var field = new FormField<T>(name, initialValue);
        _fields[name] = field;
        return field;
    }

    public bool TryGet<T>(string name, out FormField<T>? field)
    {
        if (_fields.TryGetValue(name, out var existing) &&
            existing is FormField<T> typed)
        {
            field = typed;
            return true;
        }

        field = null;
        return false;
    }

    public string? Error(string name) =>
        _fields.TryGetValue(name, out var field)
            ? GetErrorFromField(field)
            : null;

    public bool Validate()
    {
        foreach (var field in _fields.Values)
        {
            InvokeValidate(field);
        }

        return _fields.Values.All(field => GetErrorFromField(field) is null);
    }

    public async Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
    {
        _validationCancellation?.Cancel();
        _validationCancellation?.Dispose();
        _validationCancellation = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken);

        foreach (var field in _fields.Values)
        {
            await InvokeValidateAsync(field, _validationCancellation.Token);
        }

        return _fields.Values.All(field => GetErrorFromField(field) is null);
    }

    public async Task<bool> SubmitAsync(
        Func<Task> submit,
        CancellationToken cancellationToken = default)
    {
        if (!await ValidateAsync(cancellationToken))
        {
            return false;
        }

        IsSubmitting = true;
        try
        {
            await submit();
            return true;
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    private static void InvokeValidate(object field) =>
        field.GetType().GetMethod(nameof(FormField<object>.Validate))!.Invoke(field, null);

    private static Task InvokeValidateAsync(object field, CancellationToken token) =>
        (Task)field.GetType()
            .GetMethod("ValidateAsync",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)!
            .Invoke(field, [token])!;

    private static string? GetErrorFromField(object field) =>
        (string?)field.GetType().GetProperty(nameof(FormField<object>.Error))!
            .GetValue(field);
}

/// <summary>State controller for multi-step forms and surveys.</summary>
public sealed class FormWizardController(int stepCount)
{
    public int StepCount { get; } = stepCount > 0
        ? stepCount
        : throw new ArgumentOutOfRangeException(nameof(stepCount));

    public int CurrentStep { get; private set; }
    public bool IsFirstStep => CurrentStep == 0;
    public bool IsLastStep => CurrentStep == StepCount - 1;
    public bool IsComplete { get; private set; }

    public bool Next(Func<bool>? validateCurrentStep = null)
    {
        if (validateCurrentStep is not null && !validateCurrentStep())
        {
            return false;
        }

        if (IsLastStep)
        {
            IsComplete = true;
            return true;
        }

        CurrentStep++;
        return true;
    }

    public bool Back()
    {
        if (IsFirstStep)
        {
            return false;
        }

        CurrentStep--;
        IsComplete = false;
        return true;
    }
}
