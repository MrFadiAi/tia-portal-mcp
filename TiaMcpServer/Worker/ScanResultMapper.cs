using System.Text.Json;

namespace TiaMcpServer.Worker;

/// <summary>
/// Maps the worker's lightweight <c>scan_project</c> payload (ProjectScanReader output:
/// names + pairing + counts) to a <see cref="ScannedProject"/>. The payload already
/// matches the historical contract shape (camelCase), so this is deserialize + version
/// stamping — pure and Siemens-free, link-compiled into the test project.
/// </summary>
public static class ScanResultMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static ScannedProject Map(string scanJson, int version, string displayName)
    {
        try
        {
            var project = JsonSerializer.Deserialize<ScannedProject>(scanJson, JsonOptions)
                          ?? new ScannedProject();
            project.Version = version;
            project.DisplayName = displayName;
            // The worker payload carries the lists; DeviceCount is derived here exactly as
            // the old tree parser derived it (deviceNames.Count).
            project.DeviceCount = project.DeviceNames.Count;
            return project;
        }
        catch (JsonException)
        {
            return new ScannedProject
            {
                Name = "Unknown Project",
                Version = version,
                DisplayName = displayName
            };
        }
    }
}
