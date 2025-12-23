using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using Newtonsoft.Json;
using FileAccess = Godot.FileAccess;

public partial class SettingsManager : InstancedNode<SettingsManager>
{
    private const string FileAccessPath = "user://settings.json";

    private Dictionary<string, object> _settings = new();

    public Action OnSettingsLoaded;
    
    public override void _Ready()
    {
        base._Ready();
        LoadSettings();
    }

    public T GetSetting<T>(string key, T defaultValue = default)
    {
        if (_settings.TryGetValue(key, out object value) && value is T typedValue)
        {
            return typedValue;
        }
        
        return defaultValue;
    }
    
    public void SetSetting<T>(string key, T value)
    {
        if (_settings.ContainsKey(key))
        {
            _settings[key] = value;
        }
        else
        {
            _settings.Add(key, value);
        }
        
        SaveSettings();
    }
    
    public void SaveSettings()
    {
        using var saveFile = FileAccess.Open(FileAccessPath, FileAccess.ModeFlags.Write);

        // Json provides a static method to serialized JSON string.
        var jsonString = JsonConvert.SerializeObject(_settings, Formatting.Indented);

        // Store the save dictionary as a new line in the save file.
        saveFile.StoreLine(jsonString);
        
        GD.Print($"Settings saved to {FileAccessPath}");
    }
    
    public void LoadSettings()
    {
        if (!FileAccess.FileExists(FileAccessPath))
            return;
        
        using var loadFile = FileAccess.Open(FileAccessPath, FileAccess.ModeFlags.Read);

        // Read the entire file content.
        var jsonString = loadFile.GetAsText();

        // Deserialize the JSON string back into a dictionary.
        _settings = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString) ?? new Dictionary<string, object>();
        
        OnSettingsLoaded?.Invoke();
    }
}