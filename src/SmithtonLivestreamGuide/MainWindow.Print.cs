using System.Diagnostics;
using System.Net;
using System.Text;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;

namespace SmithtonLivestreamGuide;

// Avalonia has no printing support, so Print writes the guide out as a self-contained web page
// (Poppins embedded) that opens the browser's print dialog as soon as it loads.
public partial class MainWindow
{
    private async void PrintButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var path = Path.Combine(Path.GetTempPath(), "SmithtonLivestreamGuide-Print.html");
            await File.WriteAllTextAsync(path, BuildPrintHtml(), Encoding.UTF8);
            Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Couldn't open the print view", ex.Message);
        }
    }

    // Walks the on-screen guide so the printout always matches it. Buttons are skipped.
    private string BuildPrintHtml()
    {
        var body = new StringBuilder();
        body.Append("<h1>Smithton Livestream Guide</h1>\n");
        body.Append("<p class=\"subtitle\">Step-by-step reference for running the Sunday livestream.</p>\n");

        foreach (var child in GuideContentPanel.Children)
        {
            switch (child)
            {
                case TextBlock textBlock:
                    AppendTextBlock(body, textBlock);
                    break;

                case StackPanel row when row.Children.OfType<TextBlock>().FirstOrDefault() is { } rowText:
                    AppendTextBlock(body, rowText);
                    break;

                case Border { Classes: var classes } when classes.Contains("note"):
                    body.Append("<div class=\"note\">").Append(InlineHtml(NoteText)).Append("</div>\n");
                    break;
            }
        }

        return $$"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
            <meta charset="utf-8">
            <title>Smithton Livestream Guide</title>
            <style>
            {{FontFace("Poppins-Regular.ttf", 400)}}
            {{FontFace("Poppins-SemiBold.ttf", 600)}}
            {{FontFace("Poppins-Bold.ttf", 700)}}
            @page { margin: 18mm; }
            * { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
            body { font-family: Poppins, sans-serif; color: #262A30; margin: 24px; }
            @media print { body { margin: 0; } }
            h1 { font-size: 20pt; color: #16324F; margin: 0 0 2pt; }
            .subtitle { font-size: 10pt; color: #6B7280; margin: 0 0 4pt; }
            h2 { font-size: 16pt; color: #1E3A5F; margin: 18pt 0 6pt; break-after: avoid; }
            h3 { font-size: 12pt; font-weight: 600; color: #B4690E; margin: 10pt 0 3pt; break-after: avoid; }
            p { margin: 1.5pt 0; }
            .l1 { margin-left: 20pt; font-size: 10.5pt; color: #4B5563; }
            .l2 { margin-left: 36pt; font-size: 10pt; color: #6B7280; }
            .note { margin-top: 18pt; padding: 9pt 12pt; background: #FEF6E0; border: 1.5px solid #F0CB6B;
                    border-radius: 6px; color: #7A5A00; font-weight: 700; font-size: 11pt; break-inside: avoid; }
            </style>
            </head>
            <body>
            {{body}}
            <script>document.fonts.ready.then(() => window.print());</script>
            </body>
            </html>
            """;
    }

    private static void AppendTextBlock(StringBuilder html, TextBlock textBlock)
    {
        var (open, close) = textBlock.Classes switch
        {
            var c when c.Contains("section") => ("<h2>", "</h2>"),
            var c when c.Contains("sub") => ("<h3>", "</h3>"),
            var c when c.Contains("l1") => ("<p class=\"l1\">", "</p>"),
            var c when c.Contains("l2") => ("<p class=\"l2\">", "</p>"),
            _ => ("<p>", "</p>"),
        };

        html.Append(open).Append(InlineHtml(textBlock)).Append(close).Append('\n');
    }

    // Plain text, or text with bold Runs (the login details) kept bold.
    private static string InlineHtml(TextBlock textBlock)
    {
        if (textBlock.Inlines is not { Count: > 0 } inlines)
        {
            return WebUtility.HtmlEncode(textBlock.Text ?? string.Empty);
        }

        var html = new StringBuilder();
        foreach (var inline in inlines)
        {
            if (inline is not Run run)
            {
                continue;
            }

            var text = WebUtility.HtmlEncode(run.Text ?? string.Empty);
            html.Append(run.FontWeight >= FontWeight.Bold ? $"<strong>{text}</strong>" : text);
        }

        return html.ToString();
    }

    private static string FontFace(string fileName, int weight)
    {
        using var stream = AssetLoader.Open(new Uri($"avares://SmithtonLivestreamGuide/Fonts/{fileName}"));
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var base64 = Convert.ToBase64String(buffer.ToArray());
        return $"@font-face {{ font-family: Poppins; font-weight: {weight}; src: url(data:font/ttf;base64,{base64}) format('truetype'); }}";
    }
}
