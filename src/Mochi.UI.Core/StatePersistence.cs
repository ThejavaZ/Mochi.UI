using System.Text.Json;

namespace Mochi.UI.Core;

/// <summary>
/// Persists component state across hot reloads.
/// </summary>
public sealed class StatePersistence
{
    private readonly string _stateDirectory;
    private readonly Dictionary<string, object> _state = [];
    private bool _loaded;

    public StatePersistence(string? stateDirectory = null)
    {
        _stateDirectory = stateDirectory ?? Path.Combine(
            Path.GetTempPath(), "mochi-hotreload");
    }

    /// <summary>
    /// Saves state for a component. Key is component type name + instance id.
    /// </summary>
    public void Save<T>(string key, T value)
    {
        _state[key] = value!;
        SaveToFile();
    }

    /// <summary>
    /// Loads state for a component. Returns default if not found.
    /// </summary>
    public T? Load<T>(string key)
    {
        if (!_loaded)
        {
            LoadFromFile();
        }

        if (!_state.TryGetValue(key, out var value))
        {
            return default;
        }

        // Handle JsonElement deserialization from file
        if (value is JsonElement element)
        {
            return element.Deserialize<T>();
        }

        return value is T typed ? typed : default;
    }

    /// <summary>
    /// Checks if state exists for a key.
    /// </summary>
    public bool HasState(string key)
    {
        if (!_loaded)
        {
            LoadFromFile();
        }

        return _state.ContainsKey(key);
    }

    /// <summary>
    /// Clears all persisted state.
    /// </summary>
    public void Clear()
    {
        _state.Clear();
        _loaded = true;
        var file = GetStateFile();
        if (File.Exists(file))
        {
            File.Delete(file);
        }
    }

    /// <summary>Removes all persisted keys starting with <paramref name="prefix"/>.</summary>
    public void ClearPrefix(string prefix)
    {
        if (!_loaded)
        {
            LoadFromFile();
        }

        var keys = _state.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        foreach (var key in keys)
        {
            _state.Remove(key);
        }

        if (keys.Length > 0)
        {
            SaveToFile();
        }
    }

    private string GetStateFile() =>
        Path.Combine(_stateDirectory, "state.json");

    private void SaveToFile()
    {
        try
        {
            Directory.CreateDirectory(_stateDirectory);
            var json = JsonSerializer.Serialize(_state, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(GetStateFile(), json);
        }
        catch
        {
            // State persistence is best-effort
        }
    }

    private void LoadFromFile()
    {
        _loaded = true;
        var file = GetStateFile();
        if (!File.Exists(file))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(file);
            var loaded = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
            if (loaded is not null)
            {
                foreach (var (key, element) in loaded)
                {
                    _state[key] = element;
                }
            }
        }
        catch
        {
            // Corrupted state file, start fresh
        }
    }
}
