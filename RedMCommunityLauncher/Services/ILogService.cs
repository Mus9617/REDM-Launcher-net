namespace RedMCommunityLauncher.Services;

public interface ILogService
{
    Task LogAsync(string message, Exception? exception = null);
}
