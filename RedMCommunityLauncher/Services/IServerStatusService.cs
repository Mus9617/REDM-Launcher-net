using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public interface IServerStatusService
{
    Task<ServerProbeResult> CheckServerAsync(string host, int port, CancellationToken cancellationToken = default);
}
