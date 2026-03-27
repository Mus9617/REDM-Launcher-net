using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using RedMCommunityLauncher.Services;

namespace RedMCommunityLauncher.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IAppSettingsService _settingsService;
    private readonly IRedmDetectionService _detectionService;
    private readonly IFilePickerService _filePickerService;
    private readonly ILogService _logService;

    public SettingsViewModel(
        IAppSettingsService settingsService,
        IRedmDetectionService detectionService,
        IFilePickerService filePickerService,
        ILogService logService)
    {
        _settingsService = settingsService;
        _detectionService = detectionService;
        _filePickerService = filePickerService;
        _logService = logService;
    }

    public event EventHandler? CloseRequested;

    [ObservableProperty]
    private string executablePath = string.Empty;

    [ObservableProperty]
    private string savedPathDisplay = "No hay una ruta guardada.";

    [ObservableProperty]
    private string helperMessage = "Selecciona RedM.exe si la deteccion automatica no encuentra la instalacion.";

    [ObservableProperty]
    private bool isBusy;

    public Task InitializeAsync()
    {
        var config = _settingsService.CurrentConfig;
        ExecutablePath = config.RedmExecutablePath ?? string.Empty;
        SavedPathDisplay = string.IsNullOrWhiteSpace(config.RedmExecutablePath)
            ? "No hay una ruta guardada."
            : config.RedmExecutablePath;

        return Task.CompletedTask;
    }

    public async Task BrowseForExecutableAsync(Window ownerWindow)
    {
        var path = await _filePickerService.PickRedmExecutableAsync(ownerWindow);

        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        ExecutablePath = path;
        HelperMessage = "Ruta seleccionada. Guarda los cambios para aplicarla.";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        IsBusy = true;

        try
        {
            if (!_detectionService.IsValidExecutablePath(ExecutablePath))
            {
                HelperMessage = "La ruta debe apuntar directamente a un archivo RedM.exe existente.";
                return;
            }

            var normalizedPath = Path.GetFullPath(ExecutablePath);
            await _settingsService.UpdateRedmPathAsync(normalizedPath, false);

            SavedPathDisplay = normalizedPath;
            HelperMessage = "Configuracion guardada correctamente.";
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception exception)
        {
            HelperMessage = "No se pudo guardar la configuracion local.";
            await _logService.LogAsync("Saving settings failed.", exception);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RestoreAutomaticDetectionAsync()
    {
        IsBusy = true;

        try
        {
            var detection = await _detectionService.DetectAsync();

            if (detection.IsDetected && !string.IsNullOrWhiteSpace(detection.ExecutablePath))
            {
                ExecutablePath = detection.ExecutablePath;
                SavedPathDisplay = detection.ExecutablePath;
                HelperMessage = "Deteccion automatica completada. La ruta ha quedado guardada.";
                await _settingsService.UpdateRedmPathAsync(detection.ExecutablePath, true);
                CloseRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            ExecutablePath = string.Empty;
            SavedPathDisplay = "No hay una ruta guardada.";
            HelperMessage = "No se encontro una instalacion automatica de RedM. Puedes seleccionarla manualmente.";
            await _settingsService.ResetToDefaultsAsync();
        }
        catch (Exception exception)
        {
            HelperMessage = "La deteccion automatica no pudo completarse.";
            await _logService.LogAsync("Automatic RedM detection from settings failed.", exception);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }
}
