using Microsoft.UI.Xaml;
using RedMCommunityLauncher.Helpers;
using RedMCommunityLauncher.Services;
using RedMCommunityLauncher.ViewModels;
using RedMCommunityLauncher.Views;

namespace RedMCommunityLauncher;

public partial class App : Application
{
    private readonly ServiceRegistry _services = new();
    private Window? _mainWindow;

    public App()
    {
        InitializeComponent();
        UnhandledException += OnUnhandledException;
        ConfigureServices();
    }

    public static T GetService<T>() where T : class
    {
        return ((App)Current)._services.GetService<T>();
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        var logService = GetService<ILogService>();

        try
        {
            await GetService<IAppSettingsService>().InitializeAsync();

            _mainWindow = GetService<MainWindow>();
            _mainWindow.Activate();
        }
        catch (Exception exception)
        {
            await logService.LogAsync("Startup failure", exception);
            throw;
        }
    }

    private void ConfigureServices()
    {
        _services.AddSingleton<ILogService>(new LogService());
        _services.AddSingleton<IAppSettingsService>(provider => new AppSettingsService(provider.GetService<ILogService>()));
        _services.AddSingleton<IRedmDetectionService>(provider => new RedmDetectionService(provider.GetService<ILogService>()));
        _services.AddSingleton<IServerStatusService>(provider => new ServerStatusService(provider.GetService<ILogService>()));
        _services.AddSingleton<ILauncherService>(provider => new LauncherService(provider.GetService<ILogService>()));
        _services.AddSingleton<IDialogService>(new DialogService());
        _services.AddSingleton<IFilePickerService>(provider => new FilePickerService(provider.GetService<ILogService>()));
        _services.AddSingleton<IWindowService>(provider => new WindowService(provider));

        _services.AddSingleton<MainWindowViewModel>(provider =>
            new MainWindowViewModel(
                provider.GetService<IAppSettingsService>(),
                provider.GetService<IRedmDetectionService>(),
                provider.GetService<IServerStatusService>(),
                provider.GetService<ILauncherService>(),
                provider.GetService<IWindowService>(),
                provider.GetService<IDialogService>(),
                provider.GetService<ILogService>()));

        _services.AddTransient<SettingsViewModel>(provider =>
            new SettingsViewModel(
                provider.GetService<IAppSettingsService>(),
                provider.GetService<IRedmDetectionService>(),
                provider.GetService<IFilePickerService>(),
                provider.GetService<ILogService>()));

        _services.AddTransient<MainWindow>(_ => new MainWindow());
        _services.AddTransient<SettingsWindow>(_ => new SettingsWindow());
    }

    private async void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        try
        {
            await GetService<ILogService>().LogAsync("Unhandled UI exception", e.Exception);
        }
        catch
        {
        }
    }
}
