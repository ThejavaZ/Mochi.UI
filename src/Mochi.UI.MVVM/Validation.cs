namespace Mochi.UI.MVVM;

/// <summary>
/// A single validation error for a property.
/// </summary>
public sealed record ValidationError(string PropertyName, string Message);

/// <summary>
/// Result of validating a ViewModel or property.
/// </summary>
public sealed class ValidationResult
{
    public static ValidationResult Valid { get; } = new();

    public bool IsValid { get; }
    public IReadOnlyList<ValidationError> Errors { get; }

    public ValidationResult(IReadOnlyList<ValidationError> errors)
    {
        Errors = errors;
        IsValid = errors.Count == 0;
    }

    private ValidationResult()
    {
        Errors = [];
        IsValid = true;
    }

    /// <summary>
    /// Gets the first error message for a property, or null.
    /// </summary>
    public string? GetError(string propertyName) =>
        Errors.FirstOrDefault(e => e.PropertyName == propertyName)?.Message;

    /// <summary>
    /// Gets all error messages for a property.
    /// </summary>
    public IEnumerable<string> GetErrors(string propertyName) =>
        Errors.Where(e => e.PropertyName == propertyName)
              .Select(e => e.Message);
}

/// <summary>
/// A validation rule for a ViewModel property.
/// </summary>
public sealed record ValidationRule(
    string PropertyName,
    Func<object?, string?> Validate);

/// <summary>
/// Fluent validation builder for ViewModels.
/// </summary>
public sealed class Validator
{
    private readonly List<ValidationRule> _rules = [];

    /// <summary>
    /// Adds a validation rule for a property.
    /// </summary>
    public Validator Rule(
        string propertyName,
        Func<object?, string?> validate)
    {
        _rules.Add(new ValidationRule(propertyName, validate));
        return this;
    }

    /// <summary>
    /// Adds a required validation rule.
    /// </summary>
    public Validator Required(string propertyName, string? message = null) =>
        Rule(propertyName, value =>
            string.IsNullOrWhiteSpace(value?.ToString())
                ? message ?? $"{propertyName} is required."
                : null);

    /// <summary>
    /// Adds a maximum length validation rule.
    /// </summary>
    public Validator MaxLength(
        string propertyName,
        int maxLength,
        string? message = null) =>
        Rule(propertyName, value =>
            value?.ToString()?.Length > maxLength
                ? message ?? $"{propertyName} must be at most {maxLength} characters."
                : null);

    /// <summary>
    /// Adds an email format validation rule.
    /// </summary>
    public Validator Email(string propertyName, string? message = null) =>
        Rule(propertyName, value =>
        {
            var str = value?.ToString();
            if (string.IsNullOrWhiteSpace(str))
            {
                return null; // Required handles empty
            }

            return str.Contains('@') && str.Contains('.')
                ? null
                : message ?? $"{propertyName} must be a valid email address.";
        });

    /// <summary>
    /// Adds a custom validation rule.
    /// </summary>
    public Validator When(
        string propertyName,
        Func<bool> condition,
        Func<object?, string?> validate) =>
        Rule(propertyName, value =>
            condition() ? validate(value) : null);

    /// <summary>
    /// Validates an object against all rules.
    /// </summary>
    public ValidationResult Validate(object target)
    {
        var errors = new List<ValidationError>();

        foreach (var rule in _rules)
        {
            var property = target.GetType().GetProperty(rule.PropertyName);
            if (property is null)
            {
                continue;
            }

            var value = property.GetValue(target);
            var message = rule.Validate(value);
            if (message is not null)
            {
                errors.Add(new ValidationError(rule.PropertyName, message));
            }
        }

        return new ValidationResult(errors);
    }

    /// <summary>
    /// Validates a single property.
    /// </summary>
    public ValidationResult ValidateProperty(
        object target,
        string propertyName)
    {
        var errors = new List<ValidationError>();

        foreach (var rule in _rules.Where(r => r.PropertyName == propertyName))
        {
            var property = target.GetType().GetProperty(rule.PropertyName);
            if (property is null)
            {
                continue;
            }

            var value = property.GetValue(target);
            var message = rule.Validate(value);
            if (message is not null)
            {
                errors.Add(new ValidationError(rule.PropertyName, message));
            }
        }

        return new ValidationResult(errors);
    }
}
