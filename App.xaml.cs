using System;
using System.Linq;
using AudioChanger.Services;
using AudioChanger.Models;
using Hardcodet.Wpf.TaskbarNotification;
using System.Windows;

namespace AudioChanger
{
    public partial class App : Application
    {
        private static AudioDeviceManager? _audioDeviceManager;
        private static ConfigManager? _configManager;
        private static HotkeyManager? _hotkeyManager;
        private static TaskbarIcon? _notifyIcon;
        private static MainWindow? _mainWindow;

        public static AudioDeviceManager AudioDeviceManager => _audioDeviceManager ?? throw new InvalidOperationException("AudioDeviceManager not initialized");
        public static ConfigManager ConfigManager => _configManager ?? throw new InvalidOperationException("ConfigManager not initialized");
        public static HotkeyManager HotkeyManager => _hotkeyManager ?? throw new InvalidOperationException("HotkeyManager not initialized");

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Initialize services
            _audioDeviceManager = new AudioDeviceManager();
            _configManager = new ConfigManager();
            _hotkeyManager = new HotkeyManager(_audioDeviceManager, _configManager);

            // Sync config with registry state (don't modify registry on startup)
            var config = _configManager.LoadConfig();
            bool registryAutoStart = _configManager.IsAutoStartEnabled();
            if (config.AutoStart != registryAutoStart)
            {
                config.AutoStart = registryAutoStart;
                _configManager.SaveConfig(config);
            }

            // Initialize tray icon
            _notifyIcon = (TaskbarIcon)FindResource("NotifyIcon");
            _notifyIcon.TrayMouseDoubleClick += NotifyIcon_TrayMouseDoubleClick;

            // Show settings window if --settings argument is passed
            if (e.Args.Any(a => a.Equals("--settings", StringComparison.OrdinalIgnoreCase)))
            {
                ShowSettingsWindow();
            }
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            _hotkeyManager?.Dispose();
            _audioDeviceManager?.Dispose();
        }

        private void ShowSettings_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsWindow();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Shutdown();
        }

        private void NotifyIcon_TrayMouseDoubleClick(object sender, RoutedEventArgs e)
        {
            ShowSettingsWindow();
        }

        public static void ShowSettingsWindow()
        {
            if (_mainWindow == null || !_mainWindow.IsLoaded)
            {
                _mainWindow = new MainWindow();
                _mainWindow.Show();
            }
            else
            {
                // If window is hidden, show it
                _mainWindow.Show();
                _mainWindow.Activate();
                _mainWindow.WindowState = WindowState.Normal;
            }
        }

        public static void CloseSettingsWindow()
        {
            if (_mainWindow != null && _mainWindow.IsLoaded)
            {
                _mainWindow.Hide();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _notifyIcon?.Dispose();
            base.OnExit(e);
        }
    }
}