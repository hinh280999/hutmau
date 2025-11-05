using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using WorkTimeCalculator.Models;

namespace WorkTimeCalculator.Services
{
    public class StorageService
    {
        private readonly string _root;
        private readonly string _historyPath;
        private readonly string _settingsPath;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public StorageService()
        {
            _root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WorkTimeCalculator");
            Directory.CreateDirectory(_root);
            _historyPath = Path.Combine(_root, "history.json");
            _settingsPath = Path.Combine(_root, "settings.json");
        }

        public List<WorkDayEntry> LoadHistory()
        {
            if (!File.Exists(_historyPath)) return new();
            var json = File.ReadAllText(_historyPath);
            return JsonSerializer.Deserialize<List<WorkDayEntry>>(json, JsonOptions) ?? new();
        }

        public void SaveHistory(List<WorkDayEntry> entries)
        {
            var json = JsonSerializer.Serialize(entries, JsonOptions);
            File.WriteAllText(_historyPath, json);
        }

        public SettingsModel LoadSettings()
        {
            if (!File.Exists(_settingsPath)) return new();
            var json = File.ReadAllText(_settingsPath);
            var s = JsonSerializer.Deserialize<SettingsModel>(json, JsonOptions) ?? new();
            try { s.Validate(); }
            catch { s = new SettingsModel(); SaveSettings(s); }
            return s;
        }

        public void SaveSettings(SettingsModel settings)
        {
            settings.Validate();
            var json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(_settingsPath, json);
        }
    }
}
