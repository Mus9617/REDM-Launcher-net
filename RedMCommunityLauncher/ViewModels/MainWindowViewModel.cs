using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using RedMCommunityLauncher.Helpers;
using RedMCommunityLauncher.Models;
using RedMCommunityLauncher.Services;

namespace RedMCommunityLauncher.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IAppSettingsService _settingsService;
    private readonly IRedmDetectionService _detectionService;
    private readonly IServerStatusService _serverStatusService;
    private readonly ILauncherService _launcherService;
    private readonly IWindowService _windowService;
    private readonly IDialogService _dialogService;
    private readonly ILogService _logService;

    public MainWindowViewModel(
        IAppSettingsService settingsService,
        IRedmDetectionService detectionService,
        IServerStatusService serverStatusService,
        ILauncherService launcherService,
        IWindowService windowService,
        IDialogService dialogService,
        ILogService logService)
    {
        _settingsService = settingsService;
        _detectionService = detectionService;
        _serverStatusService = serverStatusService;
        _launcherService = launcherService;
        _windowService = windowService;
        _dialogService = dialogService;
        _logService = logService;

        CommunityName = LauncherInfo.CommunityName;
        WelcomeHeadline = LauncherInfo.WelcomeHeadline;
        WelcomeSubheadline = LauncherInfo.WelcomeSubheadline;
        Endpoint = "Acceso configurado";

        _settingsService.ConfigurationChanged += OnConfigurationChanged;
    }

    [ObservableProperty]
    private string communityName = string.Empty;

    [ObservableProperty]
    private string welcomeHeadline = string.Empty;

    [ObservableProperty]
    private string welcomeSubheadline = string.Empty;

    [ObservableProperty]
    private string endpoint = string.Empty;

    [ObservableProperty]
    private string redmStatusTitle = "Comprobando";

    [ObservableProperty]
    private string redmStatusDetail = "Buscando instalacion local de RedM.";

    [ObservableProperty]
    private string redmPathDisplay = "No configurada";

    [ObservableProperty]
    private string redmStatusGlyph = "\uE9CE";

    [ObservableProperty]
    private Brush redmStatusBrush = new SolidColorBrush(Colors.Goldenrod);

    [ObservableProperty]
    private string serverStatusTitle = "No comprobado";

    [ObservableProperty]
    private string serverStatusDetail = "Usa el boton para consultar el endpoint del servidor.";

    [ObservableProperty]
    private string serverStatusGlyph = "\uE946";

    [ObservableProperty]
    private Brush serverStatusBrush = new SolidColorBrush(Colors.SlateGray);

    [ObservableProperty]
    private bool isBusy;

    public async Task InitializeAsync()
    {
        try
        {
            await RefreshRedmStateAsync();
        }
        catch (Exception exception)
        {
            await _logService.LogAsync("Main window initialization failed.", exception);
        }
    }

    [RelayCommand]
    private async Task PlayAsync()
    {
        IsBusy = true;

        try
        {
            var resolution = await _detectionService.ResolveExecutableAsync(_settingsService.CurrentConfig.RedmExecutablePath);
            ApplyDetectionResult(resolution);

            if (!resolution.IsDetected || string.IsNullOrWhiteSpace(resolution.ExecutablePath))
            {
                await _dialogService.ShowMessageAsync(
                    "RedM no configurado",
                    "No se encontro una instalacion valida de RedM. Abre Ajustes y selecciona RedM.exe antes de continuar.");
                return;
            }

            var launchResult = await _launcherService.LaunchAsync(resolution.ExecutablePath, LauncherInfo.ServerEndpoint);

            if (!launchResult.IsSuccess)
            {
                await _dialogService.ShowMessageAsync("No se pudo iniciar RedM", launchResult.Message);
                return;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CheckServerAsync()
    {
        IsBusy = true;

        try
        {
            var probe = await _serverStatusService.CheckServerAsync(LauncherInfo.ServerIp, LauncherInfo.ServerPort);
            ApplyServerResult(probe);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void OpenSettings()
    {
        _windowService.ShowSettingsWindow();
    }

    [RelayCommand]
    private void Exit()
    {
        _windowService.ExitApplication();
    }

    private async void OnConfigurationChanged(object? sender, AppConfig e)
    {
        await RefreshRedmStateAsync();
    }

    private async Task RefreshRedmStateAsync()
    {
        var resolution = await _detectionService.ResolveExecutableAsync(_settingsService.CurrentConfig.RedmExecutablePath);
        ApplyDetectionResult(resolution);
    }

    private void ApplyDetectionResult(DetectionResult result)
    {
        if (result.IsDetected && !string.IsNullOrWhiteSpace(result.ExecutablePath))
        {
            RedmStatusTitle = "Instalado";
            RedmStatusDetail = result.Message;
            RedmPathDisplay = result.ExecutablePath;
            RedmStatusGlyph = "\uE73E";
            RedmStatusBrush = new SolidColorBrush(Colors.MediumSeaGreen);
            return;
        }

        RedmStatusTitle = "No encontrado";
        RedmStatusDetail = result.Message;
        RedmPathDisplay = "No configurada";
        RedmStatusGlyph = "\uEA39";
        RedmStatusBrush = new SolidColorBrush(Colors.IndianRed);
    }

    private void ApplyServerResult(ServerProbeResult result)
    {
        ServerStatusTitle = result.Title;
        ServerStatusDetail = result.Detail;

        switch (result.State)
        {
            case ServerState.Online:
                ServerStatusGlyph = "\uE73E";
                ServerStatusBrush = new SolidColorBrush(Colors.MediumSeaGreen);
                break;
            case ServerState.Offline:
                ServerStatusGlyph = "\uEA39";
                ServerStatusBrush = new SolidColorBrush(Colors.IndianRed);
                break;
            case ServerState.Unavailable:
                ServerStatusGlyph = "\uE946";
                ServerStatusBrush = new SolidColorBrush(Colors.Goldenrod);
                break;
            default:
                ServerStatusGlyph = "\uE946";
                ServerStatusBrush = new SolidColorBrush(Colors.SlateGray);
                break;
        }
    }
}
