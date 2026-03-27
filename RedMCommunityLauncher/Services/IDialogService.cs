using Microsoft.UI.Xaml;

namespace RedMCommunityLauncher.Services;

public interface IDialogService
{
    void Initialize(Window hostWindow);

    Task ShowMessageAsync(string title, string message, string closeText = "Entendido");
}
