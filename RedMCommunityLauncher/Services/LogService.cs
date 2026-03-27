using System.Text;
using RedMCommunityLauncher.Helpers;

namespace RedMCommunityLauncher.Services;

public sealed class LogService : ILogService
{
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task LogAsync(string message, Exception? exception = null)
    {
        var builder = new StringBuilder()
            .Append('[')
            .Append(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            .Append("] ")
            .Append(message);

        if (exception is not null)
        {
            builder.AppendLine()
                .Append(exception);
        }

        await _lock.WaitAsync();

        try
        {
            Directory.CreateDirectory(LauncherInfo.LogsFolderPath);
            await File.AppendAllTextAsync(LauncherInfo.LogFilePath, builder.AppendLine().ToString());
        }
        finally
        {
            _lock.Release();
        }
    }
}
