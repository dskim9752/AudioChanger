using System;
using System.ComponentModel;
using System.Linq;
using AudioChanger.Models;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace AudioChanger.Services
{
    public class HotkeyManager : IDisposable
    {
        private readonly AudioDeviceManager _audioDeviceManager;
        private readonly ConfigManager _configManager;
        private AppConfig _config;
        private HwndSource? _source;
        private int _previousDeviceHotkeyId = 9000;
        private int _nextDeviceHotkeyId = 9001;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const uint WM_HOTKEY = 0x0312;

        private Window? _messageWindow;
        private IntPtr _windowHandle;
        private readonly string _logFilePath;

        public HotkeyManager(AudioDeviceManager audioDeviceManager, ConfigManager configManager)
        {
            _audioDeviceManager = audioDeviceManager;
            _configManager = configManager;
            
            string programDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string logDir = Path.Combine(programDataPath, "AudioChanger");
            
            // Ensure directory exists
            if (!Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }
            
            _logFilePath = Path.Combine(logDir, "hotkey_log.txt");
            _config = _configManager.LoadConfig();
            
            Log("=== HotkeyManager Started ===");
            Log($"Log file: {_logFilePath}");
            
            CreateMessageWindow();
        }

        private void Log(string message)
        {
            try
            {
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
                File.AppendAllText(_logFilePath, logMessage + Environment.NewLine);
                System.Diagnostics.Debug.WriteLine(logMessage);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to write to log: {ex.Message}");
            }
        }

        private void LogError(string message, Exception ex = null)
        {
            string fullMessage = ex == null ? $"ERROR: {message}" : $"ERROR: {message} - {ex.Message}";
            Log(fullMessage);
            if (ex != null)
            {
                Log($"Stack trace: {ex.StackTrace}");
            }
        }

        private void CreateMessageWindow()
        {
            // Create a hidden window for hotkey messages
            _messageWindow = new Window
            {
                WindowStyle = WindowStyle.None,
                Width = 0,
                Height = 0,
                ShowInTaskbar = false,
                ShowActivated = false,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Left = -10000,
                Top = -10000
            };
            
            _messageWindow.Show();
            _messageWindow.Visibility = Visibility.Hidden;
            
            // Wait for window to be fully loaded
            _messageWindow.Dispatcher.Invoke(() => 
            {
                var helper = new WindowInteropHelper(_messageWindow);
                _windowHandle = helper.Handle;
                
                if (_windowHandle == IntPtr.Zero)
                {
                    LogError("Window handle is zero!");
                    return;
                }
                
                _source = HwndSource.FromHwnd(_windowHandle);
                if (_source == null)
                {
                    LogError("Failed to create HwndSource!");
                    return;
                }
                
                _source.AddHook(HwndHook);
                
                Log($"Message window created successfully with handle: 0x{_windowHandle.ToInt64():X}");
                
                // Register hotkeys now that window is ready
                RegisterHotkeys();
            }, System.Windows.Threading.DispatcherPriority.Loaded);
        }

        public void RegisterHotkeys()
        {
            UnregisterHotkeys();

            if (!string.IsNullOrEmpty(_config.PreviousDeviceHotkey))
            {
                try
                {
                    var (key, modifier) = ParseHotkey(_config.PreviousDeviceHotkey);
                    RegisterHotKeyInternal(_previousDeviceHotkeyId, key, modifier);
                    Log($"Registered previous hotkey: {_config.PreviousDeviceHotkey}");
                }
                catch (Exception ex)
                {
                    LogError("Error registering previous device hotkey", ex);
                }
            }

            if (!string.IsNullOrEmpty(_config.NextDeviceHotkey))
            {
                try
                {
                    var (key, modifier) = ParseHotkey(_config.NextDeviceHotkey);
                    RegisterHotKeyInternal(_nextDeviceHotkeyId, key, modifier);
                    Log($"Registered next hotkey: {_config.NextDeviceHotkey}");
                }
                catch (Exception ex)
                {
                    LogError("Error registering next device hotkey", ex);
                }
            }
        }

        private void RegisterHotKeyInternal(int id, Key key, ModifierKeys modifier)
        {
            if (_windowHandle == IntPtr.Zero)
            {
                LogError("Window handle is zero, cannot register hotkey");
                return;
            }

            uint virtualKey = GetVirtualKeyCode(key);
            uint modifiers = GetModifierKeys(modifier);

            Log($"Registering hotkey - ID: {id}, Key: {key}, VirtualKey: 0x{virtualKey:X}, Modifiers: 0x{modifiers:X}");

            if (!RegisterHotKey(_windowHandle, id, modifiers, virtualKey))
            {
                int error = Marshal.GetLastWin32Error();
                throw new System.ComponentModel.Win32Exception(error);
            }
        }

        public void UnregisterHotkeys()
        {
            try
            {
                if (_source != null && _source.Handle != IntPtr.Zero)
                {
                    UnregisterHotKey(_source.Handle, _previousDeviceHotkeyId);
                    UnregisterHotKey(_source.Handle, _nextDeviceHotkeyId);
                }
            }
            catch (Exception ex)
            {
                LogError("Error unregistering hotkeys", ex);
            }
        }

        public void ReloadConfig()
        {
            _config = _configManager.LoadConfig();
            RegisterHotkeys();
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            Log($"HwndHook called - msg: 0x{msg:X}, wParam: {wParam}, lParam: {lParam}");
            
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                Log($"WM_HOTKEY received - ID: {id}");
                
                if (id == _previousDeviceHotkeyId)
                {
                    Log("Executing PreviousDevice action");
                    _audioDeviceManager.PreviousDevice(_config.DeviceNames);
                    handled = true;
                }
                else if (id == _nextDeviceHotkeyId)
                {
                    Log("Executing NextDevice action");
                    _audioDeviceManager.NextDevice(_config.DeviceNames);
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        private (Key key, ModifierKeys modifier) ParseHotkey(string hotkeyString)
        {
            // Parse hotkey string like "Ctrl+Alt+Left"
            var parts = hotkeyString.Split('+').Select(p => p.Trim()).ToList();
            
            var key = Key.None;
            var modifier = ModifierKeys.None;

            foreach (var part in parts)
            {
                switch (part.ToLower())
                {
                    case "ctrl":
                    case "control":
                        modifier |= ModifierKeys.Control;
                        break;
                    case "alt":
                        modifier |= ModifierKeys.Alt;
                        break;
                    case "shift":
                        modifier |= ModifierKeys.Shift;
                        break;
                    case "win":
                    case "windows":
                        modifier |= ModifierKeys.Windows;
                        break;
                    default:
                        key = ParseKey(part);
                        break;
                }
            }

            return (key, modifier);
        }

        private Key ParseKey(string keyString)
        {
            var keyStringLower = keyString.ToLower();
            
            // Special key mappings
            switch (keyStringLower)
            {
                case "backspace":
                    return Key.Back;
                case "space":
                    return Key.Space;
                case "enter":
                    return Key.Enter;
                case "escape":
                case "esc":
                    return Key.Escape;
                case "tab":
                    return Key.Tab;
                case "pageup":
                    return Key.PageUp;
                case "pagedown":
                    return Key.PageDown;
                case "end":
                    return Key.End;
                case "home":
                    return Key.Home;
                case "insert":
                    return Key.Insert;
                case "delete":
                    return Key.Delete;
                case "left":
                    return Key.Left;
                case "right":
                    return Key.Right;
                case "up":
                    return Key.Up;
                case "down":
                    return Key.Down;
                case "f1": return Key.F1;
                case "f2": return Key.F2;
                case "f3": return Key.F3;
                case "f4": return Key.F4;
                case "f5": return Key.F5;
                case "f6": return Key.F6;
                case "f7": return Key.F7;
                case "f8": return Key.F8;
                case "f9": return Key.F9;
                case "f10": return Key.F10;
                case "f11": return Key.F11;
                case "f12": return Key.F12;
            }
            
            // Common keys mapping
            if (keyStringLower.Length == 1)
            {
                // Single character keys
                char c = keyStringLower[0];
                if (c >= 'a' && c <= 'z')
                {
                    return (Key)Enum.Parse(typeof(Key), c.ToString().ToUpper(), true);
                }
                if (c >= '0' && c <= '9')
                {
                    return (Key)Enum.Parse(typeof(Key), $"D{c}", true);
                }
            }

            // Try to parse as enum
            try
            {
                if (Enum.IsDefined(typeof(Key), keyString))
                {
                    return (Key)Enum.Parse(typeof(Key), keyString, true);
                }
            }
            catch
            {
                // Ignore parse errors
            }

            return Key.None;
        }

        private uint GetVirtualKeyCode(Key key)
        {
            // Map WPF Key to Windows virtual key code
            // Special handling for Backspace to ensure it works correctly
            Log($"Converting WPF Key: {key}");
            
            uint vkCode;
            if (key == Key.Back)
            {
                vkCode = 0x08; // VK_BACK
                Log($"Backspace mapped to VK_BACK (0x{vkCode:X})");
            }
            else
            {
                vkCode = (uint)KeyInterop.VirtualKeyFromKey(key);
                Log($"Key {key} mapped to 0x{vkCode:X}");
            }
            
            return vkCode;
        }

        private uint GetModifierKeys(ModifierKeys modifier)
        {
            uint result = 0;
            if ((modifier & ModifierKeys.Control) != 0)
            {
                result |= MOD_CONTROL;
            }
            if ((modifier & ModifierKeys.Alt) != 0)
            {
                result |= MOD_ALT;
            }
            if ((modifier & ModifierKeys.Shift) != 0)
            {
                result |= MOD_SHIFT;
            }
            if ((modifier & ModifierKeys.Windows) != 0)
            {
                result |= MOD_WIN;
            }
            return result;
        }

        public void Dispose()
        {
            UnregisterHotkeys();
            if (_source != null)
            {
                _source.RemoveHook(HwndHook);
            }
            if (_messageWindow != null)
            {
                _messageWindow.Close();
            }
        }
    }
}
