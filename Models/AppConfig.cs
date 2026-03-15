using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AudioChanger.Models
{
    public class AppConfig
    {
        [JsonPropertyName("deviceNames")]
        public List<string> DeviceNames { get; set; } = new List<string>();

        [JsonPropertyName("previousDeviceHotkey")]
        public string? PreviousDeviceHotkey { get; set; } = "Ctrl+Alt+Left";

        [JsonPropertyName("nextDeviceHotkey")]
        public string? NextDeviceHotkey { get; set; } = "Ctrl+Alt+Right";

        [JsonPropertyName("autoStart")]
        public bool AutoStart { get; set; } = false;
    }
}