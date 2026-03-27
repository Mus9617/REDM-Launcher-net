using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public interface ILauncherService
{
    Task<LaunchResult> LaunchAsync(string executablePath, string endpoint, CancellationToken cancellationToken = default);
}
