using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace RedMCommunityLauncher.Services;

public sealed class DialogService : IDialogService
{
    private FrameworkElement? _hostElement;

    public void Initialize(Window hostWindow)
    {
        _hostElement = hostWindow.Content as FrameworkElement;
    }

    public async Task ShowMessageAsync(string title, string message, string closeText = "Entendido")
    {
        if (_hostElement is null)
        {
            return;
        }

        var dialog = new ContentDialog
        {
            Title = title,
            Content = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.WrapWholeWords,
                MaxWidth = 420
            },
            CloseButtonText = closeText,
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = _hostElement.XamlRoot
        };

        await dialog.ShowAsync();
    }
}
