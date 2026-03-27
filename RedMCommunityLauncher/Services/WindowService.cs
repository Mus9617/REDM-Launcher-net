using RedMCommunityLauncher.Helpers;
using RedMCommunityLauncher.Views;

namespace RedMCommunityLauncher.Services;

public sealed class WindowService : IWindowService
{
    private readonly ServiceRegistry _services;
    private SettingsWindow? _settingsWindow;

    public WindowService(ServiceRegistry services)
    {
        _services = services;
    }

    public void ShowSettingsWindow()
    {
        if (_settingsWindow is not null)
        {
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = _services.GetService<SettingsWindow>();
        _settingsWindow.Closed += OnSettingsWindowClosed;
        _settingsWindow.Activate();
    }

    public void ExitApplication()
    {
        Microsoft.UI.Xaml.Application.Current.Exit();
    }

    private void OnSettingsWindowClosed(object sender, object args)
    {
        if (_settingsWindow is not null)
        {
            _settingsWindow.Closed -= OnSettingsWindowClosed;
        }

        _settingsWindow = null;
    }
}
