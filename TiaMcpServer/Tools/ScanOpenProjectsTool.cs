using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using TiaMcpServer.Worker;

namespace TiaMcpServer.Tools;

[McpServerToolType]
public static class ScanOpenProjectsTool
{
    // Per-version scan timeout. The scan itself is now a lightweight count-only walk
    // (ProjectScanReader - no per-block attribute reads), but a freshly-copied
    // project that TIA has not indexed yet can still enumerate slowly, so the leash
    // is generous; if a version's enumeration truly stalls (TIA Portal modal), the
    // other versions' results still show instead of freezing the whole scan.
    private static readonly TimeSpan ScanTimeout = TimeSpan.FromSeconds(180);

    [McpServerTool(Name = "scan_open_projects")]
    [Description("Scan all installed TIA Portal versions for open projects. Returns a combined list of projects from every running TIA Portal instance across all versions (V16, V18, V21, etc.).")]
    public static async Task<string> ScanOpenProjects(
        OpennessWorkerClient workerClient)
    {
        // Step 1: Detect all installed versions (no version preference)
        var versionResult = await workerClient.GetTiaVersionAsync();
        if (versionResult.StartsWith("Error:", StringComparison.OrdinalIgnoreCase))
        {
            return versionResult;
        }

        List<VersionEntry> installedVersions;
        try
        {
            using var doc = JsonDocument.Parse(versionResult);
            var root = doc.RootElement;

            installedVersions = new List<VersionEntry>();

            // Parse installed versions array
            if (root.TryGetProperty("installedVersions", out var versionsArr))
            {
                foreach (var v in versionsArr.EnumerateArray())
                {
                    installedVersions.Add(new VersionEntry
                    {
                        MajorVersion = v.GetProperty("majorVersion").GetInt32(),
                        DisplayName = v.GetProperty("displayName").GetString() ?? ""
                    });
                }
            }
        }
        catch (Exception ex)
        {
            return $"Error: Failed to parse version data: {ex.Message}";
        }

        if (installedVersions.Count == 0)
        {
            return JsonSerializer.Serialize(new { projects = Array.Empty<object>() });
        }

        // Step 2: Browse project tree for each installed version SEQUENTIALLY.
        // Running workers in parallel causes COM contention between different
        // TIA Portal versions, making some workers hang indefinitely.
        // Sequential execution: each worker finishes in 2-5s, so the total scan
        // is still fast (~10s for 3 versions) and reliable.
        var results = new List<ScannedProject>();
        foreach (var v in installedVersions)
        {
            try
            {
                Console.Error.WriteLine($"[SCAN] Scanning {v.DisplayName}...");
                var scanResult = await workerClient.ScanProjectAsync(v.MajorVersion, ScanTimeout);

                if (scanResult.StartsWith("Error:", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Error.WriteLine($"[SCAN] {v.DisplayName}: {scanResult}");
                    results.Add(new ScannedProject
                    {
                        Error = scanResult,
                        Version = v.MajorVersion,
                        DisplayName = v.DisplayName
                    });
                }
                else
                {
                    var project = ScanResultMapper.Map(scanResult, v.MajorVersion, v.DisplayName);
                    Console.Error.WriteLine($"[SCAN] {v.DisplayName}: found project with {project.DeviceCount} devices, {project.BlockCount} blocks");
                    results.Add(project);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[SCAN] {v.DisplayName} exception: {ex.Message}");
                results.Add(new ScannedProject
                {
                    Error = $"Error scanning V{v.MajorVersion}: {ex.Message}",
                    Version = v.MajorVersion,
                    DisplayName = v.DisplayName
                });
            }
        }

        return JsonSerializer.Serialize(new
        {
            projects = results
        }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    }

    private class VersionEntry
    {
        public int MajorVersion { get; set; }
        public string DisplayName { get; set; } = "";
    }
}
