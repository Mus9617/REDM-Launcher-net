namespace RedMCommunityLauncher.Models;

public sealed class ServerProbeResult
{
    public ServerState State { get; init; } = ServerState.NotChecked;

    public string Title { get; init; } = "No comprobado";

    public string Detail { get; init; } = "Aun no se ha realizado ninguna comprobacion.";
}
