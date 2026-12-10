namespace Mochi.UI.MVVM;

/// <summary>
/// Marks a private field for automatic property generation with change notification.
/// The generator creates a public property with the same name (PascalCase).
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class ObservablePropertyAttribute : Attribute;

/// <summary>
/// Marks a method for automatic command generation.
/// The generator creates a public ICommand property named after the method + "Command".
/// The "Async" suffix is stripped from async methods, so <c>LoginAsync()</c>
/// generates <c>LoginCommand</c> (like CommunityToolkit.Mvvm).
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RelayCommandAttribute : Attribute;
