using AudioChanger.Services;
using AudioChanger.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace AudioChanger
{
    public partial class MainWindow : Window
    {
        private readonly AudioDeviceManager _audioDeviceManager;
        private readonly ConfigManager _configManager;
        private readonly HotkeyManager _hotkeyManager;
        private AppConfig? _config;
        private string? _tempPreviousHotkey;
        private string? _tempNextHotkey;
        private readonly DispatcherTimer _refreshTimer;
        private string? _lastDeviceName;

        public MainWindow()
        {
            InitializeComponent();
            
            _audioDeviceManager = App.AudioDeviceManager;
            _configManager = App.ConfigManager;
            _hotkeyManager = App.HotkeyManager;
            
            // Initialize timer for real-time device update
            _refreshTimer = new DispatcherTimer();
            _refreshTimer.Interval = TimeSpan.FromMilliseconds(500);
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
            
            LoadSettings();
            RefreshDevices();
        }

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            // Get current device name
            string currentDevice = _audioDeviceManager.GetCurrentDeviceName();
            
            // Only update if device changed
            if (currentDevice != _lastDeviceName)
            {
                _lastDeviceName = currentDevice;
                CurrentDeviceText.Text = currentDevice;
            }
        }

        private void LoadSettings()
        {
            _config = _configManager.LoadConfig();
            
            // Load device list
            RegisteredDevicesList.ItemsSource = null;
            RegisteredDevicesList.ItemsSource = _config.DeviceNames;
            
            // Load hotkeys
            PreviousHotkeyText.Text = _config.PreviousDeviceHotkey ?? "Ctrl+Alt+Left";
            NextHotkeyText.Text = _config.NextDeviceHotkey ?? "Ctrl+Alt+Right";
            
            // Load auto-start setting
            AutoStartCheckBox.IsChecked = _configManager.IsAutoStartEnabled();
        }

        private void RefreshDevices()
        {
            // Update current device
            CurrentDeviceText.Text = _audioDeviceManager.GetCurrentDeviceName();
            
            // Load available devices
            var availableDevices = _audioDeviceManager.GetAllDeviceNames();
            AvailableDevicesCombo.ItemsSource = availableDevices.Select(d => new { Name = d });
            
            if (availableDevices.Count > 0)
            {
                AvailableDevicesCombo.SelectedIndex = 0;
            }
        }

        private void AddDeviceButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = AvailableDevicesCombo.SelectedItem;
            if (selected != null)
            {
                string? deviceName = null;
                
                // Try to get Name property using reflection
                var nameProperty = selected.GetType().GetProperty("Name");
                if (nameProperty != null)
                {
                    deviceName = nameProperty.GetValue(selected)?.ToString();
                }
                
                if (!string.IsNullOrEmpty(deviceName) && _config != null)
                {
                    if (!_config.DeviceNames.Contains(deviceName))
                    {
                        _config.DeviceNames.Add(deviceName);
                        RegisteredDevicesList.ItemsSource = null;
                        RegisteredDevicesList.ItemsSource = _config.DeviceNames;
                    }
                    else
                    {
                        MessageBox.Show("이미 등록된 장치입니다.", "알림", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        private void RemoveDeviceButton_Click(object sender, RoutedEventArgs e)
        {
            if (RegisteredDevicesList.SelectedItem is string selectedDevice && !string.IsNullOrEmpty(selectedDevice))
            {
                if (_config != null)
                {
                    _config.DeviceNames.Remove(selectedDevice);
                    RegisteredDevicesList.ItemsSource = null;
                    RegisteredDevicesList.ItemsSource = _config.DeviceNames;
                }
            }
            else
            {
                MessageBox.Show("삭제할 장치를 선택하세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AutoStartCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            bool isEnabled = AutoStartCheckBox.IsChecked ?? false;
            _configManager.SetAutoStart(isEnabled);
            _config.AutoStart = isEnabled;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate hotkeys
            string previousHotkey = PreviousHotkeyText.Text.Trim();
            string nextHotkey = NextHotkeyText.Text.Trim();
            
            if (string.IsNullOrEmpty(previousHotkey) || string.IsNullOrEmpty(nextHotkey))
            {
                MessageBox.Show("단축키를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            // Validate hotkey format
            if (!IsValidHotkey(previousHotkey) || !IsValidHotkey(nextHotkey))
            {
                MessageBox.Show("올바른 단축키 형식이 아닙니다.\n예: Ctrl+Alt+Left", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            // Update config
            _config.PreviousDeviceHotkey = previousHotkey;
            _config.NextDeviceHotkey = nextHotkey;
            _config.AutoStart = AutoStartCheckBox.IsChecked ?? false;
            
            // Save config
            _configManager.SaveConfig(_config);
            
            // Reload hotkeys
            _hotkeyManager.ReloadConfig();
            
            MessageBox.Show("설정이 저장되었습니다.", "완료", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool IsValidHotkey(string hotkey)
        {
            if (string.IsNullOrWhiteSpace(hotkey)) return false;
            
            var parts = hotkey.Split('+').Select(p => p.Trim()).ToList();
            var validModifiers = new[] { "ctrl", "control", "alt", "shift", "win", "windows" };
            
            // Must have at least one key
            if (parts.Count == 0) return false;
            
            // At least one part should be a key (not a modifier)
            bool hasKey = parts.Any(p => !validModifiers.Contains(p.ToLower()));
            
            return hasKey;
        }

        private void HotkeyBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Save current value
                if (textBox.Name == "PreviousHotkeyText")
                {
                    _tempPreviousHotkey = textBox.Text;
                }
                else if (textBox.Name == "NextHotkeyText")
                {
                    _tempNextHotkey = textBox.Text;
                }
                
                // Select all text so user can overwrite or keep it
                textBox.SelectAll();
                textBox.FontStyle = FontStyles.Normal;
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void HotkeyBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Restore original value if empty or invalid
                if (string.IsNullOrWhiteSpace(textBox.Text) || 
                    textBox.Text == "키 조합을 입력하세요..." ||
                    !IsValidHotkey(textBox.Text))
                {
                    if (textBox.Name == "PreviousHotkeyText" && _tempPreviousHotkey != null)
                    {
                        textBox.Text = _tempPreviousHotkey;
                    }
                    else if (textBox.Name == "NextHotkeyText" && _tempNextHotkey != null)
                    {
                        textBox.Text = _tempNextHotkey;
                    }
                }
                
                // Reset styling
                textBox.FontStyle = FontStyles.Normal;
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void HotkeyBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Block all text input - we only handle keys through PreviewKeyDown
            e.Handled = true;
        }

        private void HotkeyBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                e.Handled = true; // Prevent default typing behavior
                
                // Build hotkey string
                var parts = new List<string>();
                
                // Get actual modifiers directly from the event
                var modifiers = Keyboard.Modifiers;
                
                // Modifier keys
                if (modifiers.HasFlag(ModifierKeys.Control))
                    parts.Add("Ctrl");
                if (modifiers.HasFlag(ModifierKeys.Alt))
                    parts.Add("Alt");
                if (modifiers.HasFlag(ModifierKeys.Shift))
                    parts.Add("Shift");
                if (modifiers.HasFlag(ModifierKeys.Windows))
                    parts.Add("Win");
                
                // Regular key (not modifier)
                Key key = e.Key;
                
                // Special handling for SystemKey (e.g., Alt+Backspace becomes System)
                if (key == Key.System && e.SystemKey != Key.None)
                {
                    key = e.SystemKey;
                }
                
                // Special handling for Backspace - process it like any other key
                if (key == Key.Back)
                {
                    parts.Add("Backspace");
                    textBox.Text = string.Join("+", parts);
                    textBox.FontStyle = FontStyles.Normal;
                    textBox.Foreground = System.Windows.Media.Brushes.Black;
                    return;
                }
                
                // Don't process modifier keys alone
                if (key == Key.LeftCtrl || key == Key.RightCtrl ||
                    key == Key.LeftAlt || key == Key.RightAlt ||
                    key == Key.LeftShift || key == Key.RightShift ||
                    key == Key.LWin || key == Key.RWin ||
                    key == Key.System)
                {
                    return;
                }
                
                // Convert key to string
                string keyString = KeyToString(key);
                
                // For other special keys, ensure they're processed
                if (string.IsNullOrEmpty(keyString))
                {
                    return;
                }
                
                parts.Add(keyString);
                
                // Display the hotkey
                textBox.Text = string.Join("+", parts);
                textBox.FontStyle = FontStyles.Normal;
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private string KeyToString(Key key)
        {
            // Handle special keys
            switch (key)
            {
                case Key.Space: return "Space";
                case Key.Return: return "Enter";
                case Key.Escape: return "Esc";
                case Key.Back: return "Backspace";
                case Key.Tab: return "Tab";
                case Key.Prior: return "PageUp";
                case Key.Next: return "PageDown";
                case Key.End: return "End";
                case Key.Home: return "Home";
                case Key.Insert: return "Insert";
                case Key.Delete: return "Delete";
                case Key.Left: return "Left";
                case Key.Right: return "Right";
                case Key.Up: return "Up";
                case Key.Down: return "Down";
                case Key.NumLock: return "NumLock";
                case Key.Scroll: return "ScrollLock";
                case Key.CapsLock: return "CapsLock";
                case Key.PrintScreen: return "PrintScreen";
                case Key.Pause: return "Pause";
                case Key.Separator: return "Separator";
                case Key.Cancel: return "Cancel";
                case Key.Execute: return "Execute";
                case Key.Help: return "Help";
                case Key.Select: return "Select";
                case Key.F1: return "F1";
                case Key.F2: return "F2";
                case Key.F3: return "F3";
                case Key.F4: return "F4";
                case Key.F5: return "F5";
                case Key.F6: return "F6";
                case Key.F7: return "F7";
                case Key.F8: return "F8";
                case Key.F9: return "F9";
                case Key.F10: return "F10";
                case Key.F11: return "F11";
                case Key.F12: return "F12";
                case Key.F13: return "F13";
                case Key.F14: return "F14";
                case Key.F15: return "F15";
                case Key.F16: return "F16";
                case Key.F17: return "F17";
                case Key.F18: return "F18";
                case Key.F19: return "F19";
                case Key.F20: return "F20";
                case Key.F21: return "F21";
                case Key.F22: return "F22";
                case Key.F23: return "F23";
                case Key.F24: return "F24";
                case Key.D0: return "0";
                case Key.D1: return "1";
                case Key.D2: return "2";
                case Key.D3: return "3";
                case Key.D4: return "4";
                case Key.D5: return "5";
                case Key.D6: return "6";
                case Key.D7: return "7";
                case Key.D8: return "8";
                case Key.D9: return "9";
                case Key.Multiply: return "Multiply";
                case Key.Add: return "Add";
                case Key.Subtract: return "Subtract";
                case Key.Divide: return "Divide";
                case Key.Decimal: return "Decimal";
            }
            
            // Handle letter keys
            if (key >= Key.A && key <= Key.Z)
            {
                return key.ToString();
            }
            
            // Handle number pad keys
            if (key >= Key.NumPad0 && key <= Key.NumPad9)
            {
                return "NumPad" + ((int)key - (int)Key.NumPad0);
            }
            
            // Default case
            return key.ToString();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            App.CloseSettingsWindow();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            Hide();
            // Don't stop timer - it should keep running to update current device
        }

        private void Window_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                // Window shown - refresh devices
                LoadSettings();
                RefreshDevices();
                if (!_refreshTimer.IsEnabled)
                {
                    _refreshTimer.Start();
                }
            }
        }
    }
}
