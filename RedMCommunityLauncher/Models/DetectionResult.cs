namespace RedMCommunityLauncher.Models;

public sealed class DetectionResult
{
    public bool IsDetected { get; init; }

    public string? ExecutablePath { get; init; }

    public string Message { get; init; } = string.Empty;

    public bool IsFromAutomaticSearch { get; init; }
}
