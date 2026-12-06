using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Win32;

namespace SmithtonLivestreamGuide;

public partial class SettingsWindow : Window
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "SmithtonLivestreamGuide";

    private bool _isLoaded;

    public SettingsWindow()
    {
        InitializeComponent();
        StartWithWindowsToggle.IsChecked = IsStartWithWindowsEnabled();
        StartWithWindowsToggle.IsEnabled = OperatingSystem.IsWindows();
        _isLoaded = true;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();

    private async void StartWithWindowsToggle_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (!_isLoaded || !OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            if (StartWithWindowsToggle.IsChecked == true)
            {
                using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
                key.SetValue(RunValueName, $"\"{Environment.ProcessPath}\"");
            }
            else
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
                key?.DeleteValue(RunValueName, throwOnMissingValue: false);
            }
        }
        catch (Exception ex)
        {
            _isLoaded = false;
            StartWithWindowsToggle.IsChecked = IsStartWithWindowsEnabled();
            _isLoaded = true;
            await MessageDialog.ShowAsync(this, "Couldn't update the Windows startup setting", ex.Message);
        }
    }

    private static bool IsStartWithWindowsEnabled()
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        var value = key?.GetValue(RunValueName) as string;
        return value != null && string.Equals(value.Trim('"'), Environment.ProcessPath, StringComparison.OrdinalIgnoreCase);
    }
}
