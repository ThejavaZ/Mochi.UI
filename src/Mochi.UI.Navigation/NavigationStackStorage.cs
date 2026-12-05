using System.Text.Json;

namespace Mochi.UI.Navigation;

/// <summary>
/// Abstraction for persisting and restoring the navigation stack.
/// </summary>
public interface INavigationStackStorage
{
    /// <summary>
    /// Saves the navigation stack as a serialized string.
    /// </summary>
    void Save(string serializedStack);

    /// <summary>
    /// Restores the navigation stack from a serialized string.
    /// Returns null if no saved state exists.
    /// </summary>
    string? Load();

    /// <summary>
    /// Clears any saved navigation state.
    /// </summary>
    void Clear();
}

/// <summary>
/// In-memory storage for testing and ephemeral sessions.
/// </summary>
public sealed class MemoryNavigationStackStorage : INavigationStackStorage
{
    private string? _state;

    public void Save(string serializedStack) =>
        _state = serializedStack;

    public string? Load() => _state;

    public void Clear() => _state = null;
}

/// <summary>
/// File-based storage for desktop applications.
/// Persists the navigation stack to a JSON file on disk.
/// </summary>
public sealed class FileNavigationStackStorage : INavigationStackStorage
{
    private readonly string _filePath;

    public FileNavigationStackStorage(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = filePath;
    }

    public void Save(string serializedStack)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(_filePath, serializedStack);
    }

    public string? Load() =>
        File.Exists(_filePath)
            ? File.ReadAllText(_filePath)
            : null;

    public void Clear()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }
}
