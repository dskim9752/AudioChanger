using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using AudioSwitcher.AudioApi;
using AudioSwitcher.AudioApi.CoreAudio;

namespace AudioChanger.Services
{
    public class AudioDeviceManager : IDisposable
    {
        private readonly CoreAudioController _audioController;
        private bool _disposed;

        public AudioDeviceManager()
        {
            _audioController = new CoreAudioController();
        }

        private void PlayNotificationSound()
        {
            try
            {
                // Play a system notification sound
                SystemSounds.Exclamation.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error playing notification sound: {ex.Message}");
            }
        }

        public List<string> GetAllDeviceNames()
        {
            var devices = _audioController.GetPlaybackDevices(DeviceState.Active);
            return devices.Select(d => d.FullName).ToList();
        }

        public string GetCurrentDeviceName()
        {
            var defaultDevice = _audioController.DefaultPlaybackDevice;
            return defaultDevice?.FullName ?? "Unknown";
        }

        public bool ChangeToDevice(string deviceName)
        {
            try
            {
                var devices = _audioController.GetPlaybackDevices(DeviceState.Active);
                var targetDevice = devices.FirstOrDefault(d => d.FullName == deviceName);

                if (targetDevice != null)
                {
                    targetDevice.SetAsDefault();
                    Debug.WriteLine($"Successfully changed to: {deviceName}");
                    PlayNotificationSound();
                    return true;
                }

                Debug.WriteLine($"Device not found: {deviceName}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error changing device: {ex.Message}");
                return false;
            }
        }

        public bool NextDevice(List<string> deviceNames)
        {
            if (deviceNames.Count == 0) return false;

            var currentDevice = GetCurrentDeviceName();
            var activeDevices = GetActiveDevicesFromList(deviceNames);

            if (activeDevices.Count == 0) return false;

            int currentIndex = activeDevices.IndexOf(currentDevice);
            int nextIndex = (currentIndex + 1) % activeDevices.Count;

            return ChangeToDevice(activeDevices[nextIndex]);
        }

        public bool PreviousDevice(List<string> deviceNames)
        {
            if (deviceNames.Count == 0) return false;

            var currentDevice = GetCurrentDeviceName();
            var activeDevices = GetActiveDevicesFromList(deviceNames);

            if (activeDevices.Count == 0) return false;

            int currentIndex = activeDevices.IndexOf(currentDevice);
            int prevIndex = (currentIndex - 1 + activeDevices.Count) % activeDevices.Count;

            return ChangeToDevice(activeDevices[prevIndex]);
        }

        private List<string> GetActiveDevicesFromList(List<string> deviceNames)
        {
            var availableDevices = GetAllDeviceNames();
            return deviceNames.Where(name => availableDevices.Contains(name)).ToList();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _audioController?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
