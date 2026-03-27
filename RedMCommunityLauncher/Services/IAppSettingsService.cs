using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public interface IAppSettingsService
{
    AppConfig CurrentConfig { get; }

    event EventHandler<AppConfig>? ConfigurationChanged;

    Task InitializeAsync();

    Task SaveAsync(AppConfig config);

    Task UpdateRedmPathAsync(string? executablePath, bool useAutomaticDetection);

    Task ResetToDefaultsAsync();
}
