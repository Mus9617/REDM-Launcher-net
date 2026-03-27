using Microsoft.Win32;
using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public sealed class RedmDetectionService : IRedmDetectionService
{
    private readonly ILogService _logService;

    public RedmDetectionService(ILogService logService)
    {
        _logService = logService;
    }

    public bool IsValidExecutablePath(string? executablePath)
    {
        if (string.IsNullOrWhiteSpace(executablePath))
        {
            return false;
        }

        try
        {
            var normalizedPath = Path.GetFullPath(executablePath);
            return File.Exists(normalizedPath)
                && string.Equals(Path.GetFileName(normalizedPath), "RedM.exe", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public async Task<DetectionResult> DetectAsync(CancellationToken cancellationToken = default)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();

        foreach (var candidate in GetCandidatePaths())
        {
            if (IsValidExecutablePath(candidate))
            {
                return new DetectionResult
                {
                    IsDetected = true,
                    ExecutablePath = Path.GetFullPath(candidate!),
                    Message = "RedM detectado automaticamente.",
                    IsFromAutomaticSearch = true
                };
            }
        }

        var registryPath = FindPathFromRegistry();
        if (IsValidExecutablePath(registryPath))
        {
            return new DetectionResult
            {
                IsDetected = true,
                ExecutablePath = Path.GetFullPath(registryPath!),
                Message = "RedM detectado desde el registro de Windows.",
                IsFromAutomaticSearch = true
            };
        }

        return new DetectionResult
        {
            IsDetected = false,
            Message = "No se encontro una instalacion automatica de RedM."
        };
    }

    public async Task<DetectionResult> ResolveExecutableAsync(string? configuredPath, CancellationToken cancellationToken = default)
    {
        if (IsValidExecutablePath(configuredPath))
        {
            return new DetectionResult
            {
                IsDetected = true,
                ExecutablePath = Path.GetFullPath(configuredPath!),
                Message = "Usando la ruta configurada por el usuario."
            };
        }

        try
        {
            return await DetectAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            await _logService.LogAsync("RedM detection failed.", exception);

            return new DetectionResult
            {
                IsDetected = false,
                Message = "No se pudo detectar RedM."
            };
        }
    }

    private static IEnumerable<string> GetCandidatePaths()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

        yield return Path.Combine(localAppData, "RedM", "RedM.exe");
        yield return Path.Combine(programFiles, "RedM", "RedM.exe");
        yield return Path.Combine(programFilesX86, "RedM", "RedM.exe");
        yield return Path.Combine(programFiles, "CitizenFX", "RedM", "RedM.exe");
        yield return Path.Combine(programFilesX86, "CitizenFX", "RedM", "RedM.exe");
    }

    private static string? FindPathFromRegistry()
    {
        foreach (var registryView in new[] { RegistryView.Registry64, RegistryView.Registry32 })
        {
            foreach (var baseHive in new[] { RegistryHive.CurrentUser, RegistryHive.LocalMachine })
            {
                try
                {
                    using var baseKey = RegistryKey.OpenBaseKey(baseHive, registryView);
                    using var uninstallKey = baseKey.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall");

                    if (uninstallKey is null)
                    {
                        continue;
                    }

                    foreach (var subKeyName in uninstallKey.GetSubKeyNames())
                    {
                        using var subKey = uninstallKey.OpenSubKey(subKeyName);
                        var displayName = subKey?.GetValue("DisplayName") as string;

                        if (string.IsNullOrWhiteSpace(displayName) || !displayName.Contains("RedM", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (subKey is null)
                        {
                            continue;
                        }

                        var displayIcon = subKey.GetValue("DisplayIcon") as string;
                        if (!string.IsNullOrWhiteSpace(displayIcon) && File.Exists(displayIcon))
                        {
                            return displayIcon;
                        }

                        var installLocation = subKey.GetValue("InstallLocation") as string;
                        if (!string.IsNullOrWhiteSpace(installLocation))
                        {
                            var candidate = Path.Combine(installLocation, "RedM.exe");
                            if (File.Exists(candidate))
                            {
                                return candidate;
                            }
                        }
                    }
                }
                catch
                {
                }
            }
        }

        return null;
    }
}
