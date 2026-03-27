namespace RedMCommunityLauncher.Models;

public sealed class LaunchResult
{
    public bool IsSuccess { get; init; }

    public bool DirectConnectionAttempted { get; init; }

    public string Message { get; init; } = string.Empty;
}
