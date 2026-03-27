using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public interface IRedmDetectionService
{
    bool IsValidExecutablePath(string? executablePath);

    Task<DetectionResult> DetectAsync(CancellationToken cancellationToken = default);

    Task<DetectionResult> ResolveExecutableAsync(string? configuredPath, CancellationToken cancellationToken = default);
}
