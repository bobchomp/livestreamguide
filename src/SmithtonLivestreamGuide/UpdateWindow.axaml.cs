using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SmithtonLivestreamGuide;

public partial class UpdateWindow : Window
{
    private readonly UpdateInfo _updateInfo = null!;
    private bool _allowClose;

    // Parameterless constructor for the XAML loader/designer only.
    public UpdateWindow()
    {
        InitializeComponent();
    }

    public UpdateWindow(UpdateInfo updateInfo) : this()
    {
        _updateInfo = updateInfo;
    }

    private async void UpdateButton_Click(object? sender, RoutedEventArgs e)
    {
        PromptPanel.IsVisible = false;
        ErrorPanel.IsVisible = false;
        ProgressPanel.IsVisible = true;
        UpdateButton.IsVisible = false;
        RetryButton.IsVisible = false;

        StatusText.Text = "Downloading update...";
        DownloadProgress.Value = 0;

        var progress = new Progress<double>(percent => DownloadProgress.Value = percent);

        try
        {
            await UpdateInstaller.DownloadAndLaunchInstallerAsync(_updateInfo.DownloadUrl, progress);

            StatusText.Text = "Installing update...";
            // Must be set before shutting down, or the Closing handler below cancels the close.
            _allowClose = true;
            App.Shutdown();
        }
        catch (Exception ex)
        {
            ProgressPanel.IsVisible = false;
            ErrorPanel.IsVisible = true;
            ErrorText.Text = $"Couldn't download or start the update. Check the internet connection and try again.\n\n{ex.Message}";
            RetryButton.IsVisible = true;
        }
    }

    // The update is mandatory: the only way this window closes is the successful handoff above.
    private void UpdateWindow_Closing(object? sender, WindowClosingEventArgs e)
    {
        if (!_allowClose)
        {
            e.Cancel = true;
        }
    }
}
