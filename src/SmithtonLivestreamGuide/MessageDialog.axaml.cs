using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SmithtonLivestreamGuide;

// Avalonia has no built-in message box, so this stands in for WPF's MessageBox.
public partial class MessageDialog : Window
{
    public MessageDialog()
    {
        InitializeComponent();
    }

    public static Task ShowAsync(Window? owner, string heading, string message)
    {
        var dialog = new MessageDialog();
        dialog.HeadingText.Text = heading;
        dialog.MessageText.Text = message;

        if (owner is { IsVisible: true })
        {
            return dialog.ShowDialog(owner);
        }

        dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        dialog.Show();
        return Task.CompletedTask;
    }

    private void OkButton_Click(object? sender, RoutedEventArgs e) => Close();
}
