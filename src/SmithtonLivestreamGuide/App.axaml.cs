using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace SmithtonLivestreamGuide;

public partial class App : Application
{
    public const string FontFamilyUri = "avares://SmithtonLivestreamGuide/Fonts#Poppins";

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        Dispatcher.UIThread.UnhandledException += OnUnhandledException;

        base.OnFrameworkInitializationCompleted();
    }

    // Show what actually went wrong instead of letting the whole guide silently disappear
    // mid-service over what might be a minor, recoverable UI bug.
    private void OnUnhandledException(object? sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;

        var owner = (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        _ = MessageDialog.ShowAsync(
            owner,
            "Unexpected Error",
            $"{e.Exception.GetType().Name}: {e.Exception.Message}\n\n{e.Exception.StackTrace}");
    }

    public static void Shutdown()
    {
        if (Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
