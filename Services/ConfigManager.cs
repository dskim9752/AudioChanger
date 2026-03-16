using System;
using AudioChanger.Models;
using System.IO;
using System.Text.Json;

namespace AudioChanger.Services
{
    public class ConfigManager
    {
        private readonly string _configPath;

        public ConfigManager()
        {
            string programDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string configDir = Path.Combine(programDataPath, "AudioChanger");
            
            // Ensure directory exists
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
            }
            
            _configPath = Path.Combine(configDir, "config.json");
        }

        public AppConfig LoadConfig()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    var config = JsonSerializer.Deserialize<AppConfig>(json);
                    return config ?? new AppConfig();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading config: {ex.Message}");
            }
            
            return new AppConfig();
        }

        public void SaveConfig(AppConfig config)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var json = JsonSerializer.Serialize(config, options);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving config: {ex.Message}");
            }
        }

        public void SetAutoStart(bool enable)
        {
            try
            {
                var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Run", true);

                if (key != null)
                {
                    var appName = "AudioChanger";

                    if (enable)
                    {
                        var appPath = Environment.ProcessPath;
                        if (!string.IsNullOrEmpty(appPath))
                        {
                            key.SetValue(appName, $"\"{appPath}\"");
                        }
                    }
                    else
                    {
                        key.DeleteValue(appName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting auto-start: {ex.Message}");
            }
        }

        public bool IsAutoStartEnabled()
        {
            try
            {
                var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Run", false);
                
                if (key != null)
                {
                    var appName = "AudioChanger";
                    var value = key.GetValue(appName);
                    return value != null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking auto-start: {ex.Message}");
            }
            
            return false;
        }
    }
}