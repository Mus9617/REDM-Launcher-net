namespace RedMCommunityLauncher.Helpers;

public static class LauncherInfo
{
    public const string ProductName = "RedMCommunityLauncher";
    public const string CommunityName = "REDENCION RP ♥";
    public const string WelcomeHeadline = "Tu camino hacia Redencion empieza aqui.";
    public const string WelcomeSubheadline = "Prepara tu cliente, revisa el estado del servidor y entra cuando todo este listo.";
    public const string ServerEndpoint = "141.94.99.137:40121";
    public const string ServerIp = "141.94.99.137";
    public const int ServerPort = 40121;

    public static string AppDataFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ProductName);

    public static string ConfigFilePath => Path.Combine(AppDataFolder, "config.json");

    public static string LogsFolderPath => Path.Combine(AppDataFolder, "Logs");

    public static string LogFilePath => Path.Combine(LogsFolderPath, "launcher.log");
}
