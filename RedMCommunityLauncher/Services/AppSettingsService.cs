using System.Text.Json;
using RedMCommunityLauncher.Helpers;
using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public sealed class AppSettingsService : IAppSettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly ILogService _logService;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public AppSettingsService(ILogService logService)
    {
        _logService = logService;
    }

    public AppConfig CurrentConfig { get; private set; } = new();

    public event EventHandler<AppConfig>? ConfigurationChanged;

    public async Task InitializeAsync()
    {
        await _lock.WaitAsync();

        try
        {
            Directory.CreateDirectory(LauncherInfo.AppDataFolder);

            if (!File.Exists(LauncherInfo.ConfigFilePath))
            {
                CurrentConfig = new AppConfig();
                await PersistAsync(CurrentConfig);
                return;
            }

            await using var stream = File.OpenRead(LauncherInfo.ConfigFilePath);
            var config = await JsonSerializer.DeserializeAsync<AppConfig>(stream, SerializerOptions);
            CurrentConfig = config ?? new AppConfig();
        }
        catch (Exception exception)
        {
            await _logService.LogAsync("Configuration file could not be loaded. Recreating defaults.", exception);
            CurrentConfig = new AppConfig();
            await PersistAsync(CurrentConfig);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(AppConfig config)
    {
        await _lock.WaitAsync();

        try
        {
            CurrentConfig = config ?? new AppConfig();
            await PersistAsync(CurrentConfig);
        }
        finally
        {
            _lock.Release();
        }

        ConfigurationChanged?.Invoke(this, CurrentConfig);
    }

    public Task UpdateRedmPathAsync(string? executablePath, bool useAutomaticDetection)
    {
        return SaveAsync(new AppConfig
        {
            RedmExecutablePath = executablePath,
            UseAutomaticDetection = useAutomaticDetection
        });
    }

    public Task ResetToDefaultsAsync()
    {
        return SaveAsync(new AppConfig());
    }

    private static async Task PersistAsync(AppConfig config)
    {
        Directory.CreateDirectory(LauncherInfo.AppDataFolder);
        await using var stream = File.Create(LauncherInfo.ConfigFilePath);
        await JsonSerializer.SerializeAsync(stream, config, SerializerOptions);
    }
}
