using System.Diagnostics;
using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public sealed class LauncherService : ILauncherService
{
    private readonly ILogService _logService;

    public LauncherService(ILogService logService)
    {
        _logService = logService;
    }

    public async Task<LaunchResult> LaunchAsync(string executablePath, string endpoint, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var normalizedPath = Path.GetFullPath(executablePath);
        if (!File.Exists(normalizedPath))
        {
            return new LaunchResult
            {
                IsSuccess = false,
                Message = "La ruta de RedM ya no existe. Revisa la configuracion."
            };
        }

        if (!string.Equals(Path.GetFileName(normalizedPath), "RedM.exe", StringComparison.OrdinalIgnoreCase))
        {
            return new LaunchResult
            {
                IsSuccess = false,
                Message = "El archivo seleccionado no parece ser RedM.exe."
            };
        }

        try
        {
            var hostOnly = endpoint.Split(':', StringSplitOptions.RemoveEmptyEntries)[0];

            if (!TryLaunchWithProtocol(hostOnly))
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = normalizedPath,
                    WorkingDirectory = Path.GetDirectoryName(normalizedPath) ?? Environment.CurrentDirectory,
                    UseShellExecute = true
                };

                Process.Start(startInfo);
            }

            return await Task.FromResult(new LaunchResult
            {
                IsSuccess = true,
                DirectConnectionAttempted = true,
                Message = "RedM se ha iniciado y el launcher ha intentado abrir la conexion directa del cliente."
            });
        }
        catch (Exception exception)
        {
            await _logService.LogAsync("Failed to launch RedM.", exception);

            return new LaunchResult
            {
                IsSuccess = false,
                Message = "No se pudo iniciar RedM. Revisa la ruta configurada o los permisos del sistema."
            };
        }
    }

    private bool TryLaunchWithProtocol(string hostOnly)
    {
        try
        {
            var protocolStartInfo = new ProcessStartInfo
            {
                FileName = $"redm://connect/{hostOnly}",
                UseShellExecute = true
            };

            Process.Start(protocolStartInfo);
            return true;
        }
        catch (Exception exception)
        {
            _ = _logService.LogAsync("RedM protocol connect attempt failed.", exception);
            return false;
        }
    }
}
