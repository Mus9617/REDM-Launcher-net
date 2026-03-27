using System.Text.Json.Serialization;

namespace RedMCommunityLauncher.Models;

public sealed class AppConfig
{
    [JsonPropertyName("redmExecutablePath")]
    public string? RedmExecutablePath { get; set; }

    [JsonPropertyName("useAutomaticDetection")]
    public bool UseAutomaticDetection { get; set; } = true;
}
