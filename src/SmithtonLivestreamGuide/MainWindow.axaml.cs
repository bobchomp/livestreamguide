using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SmithtonLivestreamGuide;

public partial class MainWindow : Window
{
    // Distance scrolled per mouse-wheel notch. The default felt too fast for this much text.
    private const double ScrollStep = 30;

    private static readonly IBrush CopiedFlashBrush = new SolidColorBrush(Color.FromRgb(0xD1, 0xF2, 0xDD));

    private bool _updateCheckStarted;

    public MainWindow()
    {
        InitializeComponent();
        FitToScreen();
        GuideScrollViewer.AddHandler(PointerWheelChangedEvent, GuideScrollViewer_PointerWheelChanged, RoutingStrategies.Tunnel);
    }

    // On a small/low-resolution laptop screen the default size can be taller than the visible
    // work area, pushing the title bar (and its close button) off-screen. Shrink to fit it.
    private void FitToScreen()
    {
        if (Screens.Primary is not { } screen)
        {
            return;
        }

        const double margin = 40;
        var workingWidth = screen.WorkingArea.Width / screen.Scaling;
        var workingHeight = screen.WorkingArea.Height / screen.Scaling;

        Width = Math.Min(Width, Math.Max(MinWidth, workingWidth - margin));
        Height = Math.Min(Height, Math.Max(MinHeight, workingHeight - margin));
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        if (_updateCheckStarted)
        {
            return;
        }
        _updateCheckStarted = true;

        var updateInfo = await UpdateChecker.CheckForUpdateAsync();
        if (updateInfo is not null)
        {
            await new UpdateWindow(updateInfo).ShowDialog(this);
        }
    }

    private void GuideScrollViewer_PointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        e.Handled = true;

        var maxOffset = Math.Max(0, GuideScrollViewer.Extent.Height - GuideScrollViewer.Viewport.Height);
        var newOffset = Math.Clamp(GuideScrollViewer.Offset.Y - e.Delta.Y * ScrollStep, 0, maxOffset);
        GuideScrollViewer.Offset = new Vector(GuideScrollViewer.Offset.X, newOffset);
    }

    private async void CopyButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string value } button || GetTopLevel(this)?.Clipboard is not { } clipboard)
        {
            return;
        }

        await clipboard.SetTextAsync(value);

        button.Background = CopiedFlashBrush;
        await Task.Delay(600);
        button.ClearValue(BackgroundProperty);
    }

    private async void OpenLinkButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string url })
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Couldn't open the link", ex.Message);
        }
    }

    private async void SettingsMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        await new SettingsWindow().ShowDialog(this);
    }

    private void ExitMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void CheckForUpdatesMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        var result = await UpdateChecker.CheckForUpdateInteractiveAsync();

        if (!result.Succeeded)
        {
            await MessageDialog.ShowAsync(this, "Couldn't check for updates",
                "Check the internet connection and try again.");
            return;
        }

        if (result.UpdateInfo is null)
        {
            await MessageDialog.ShowAsync(this, "You're up to date",
                "You're already on the latest version.");
            return;
        }

        await new UpdateWindow(result.UpdateInfo).ShowDialog(this);
    }

    private async void AboutMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        await new AboutWindow().ShowDialog(this);
    }
}
