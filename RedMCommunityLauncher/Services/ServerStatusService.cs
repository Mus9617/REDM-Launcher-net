using System.Net.Sockets;
using RedMCommunityLauncher.Models;

namespace RedMCommunityLauncher.Services;

public sealed class ServerStatusService : IServerStatusService
{
    private readonly ILogService _logService;

    public ServerStatusService(ILogService logService)
    {
        _logService = logService;
    }

    public async Task<ServerProbeResult> CheckServerAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(4));

        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(host, port, timeoutCts.Token);

            return new ServerProbeResult
            {
                State = ServerState.Online,
                Title = "Online",
                Detail = "El endpoint acepto la conexion dentro del tiempo esperado."
            };
        }
        catch (OperationCanceledException)
        {
            return new ServerProbeResult
            {
                State = ServerState.Offline,
                Title = "Offline",
                Detail = "El servidor no respondio antes de agotar el tiempo de espera."
            };
        }
        catch (SocketException exception)
        {
            await _logService.LogAsync("Server status probe failed with a socket error.", exception);

            return new ServerProbeResult
            {
                State = ServerState.Offline,
                Title = "Offline",
                Detail = "No se pudo abrir conexion TCP con el endpoint configurado."
            };
        }
        catch (Exception exception)
        {
            await _logService.LogAsync("Server status probe failed.", exception);

            return new ServerProbeResult
            {
                State = ServerState.Unavailable,
                Title = "No se pudo comprobar",
                Detail = "La comprobacion no pudo completarse de forma fiable."
            };
        }
    }
}
