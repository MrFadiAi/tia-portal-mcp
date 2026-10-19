namespace TiaMcpServer.Contracts;

public class WorkerRequest
{
    public string Method { get; set; } = string.Empty;

    public string? ProjectPath { get; set; }

    public string? BlockPath { get; set; }

    public string? YamlContent { get; set; }

    public string? PlcName { get; set; }

    public string? CrossReferenceFilter { get; set; }

    /// <summary>knowhow_unlock: the know-how protection password (provided once by the user, then cached to disk).</summary>
    public string? Password { get; set; }

    public bool AllowTiaConfirmations { get; set; }

    public string? Query { get; set; }

    public string? TypeIdentifier { get; set; }

    public string? DeviceName { get; set; }

    public string? DeviceItemName { get; set; }

    public string? IpAddress { get; set; }

    public string? SubnetMask { get; set; }

    public string? PnDeviceName { get; set; }

    public string? SubnetName { get; set; }

    public string? IoSystemName { get; set; }

    public bool Confirm { get; set; }

    /// <summary>get_block_content: bypass the "already shown" re-read optimization and return the FULL source.
    /// Used by write-tool previews (update/delete block), which need the real current content to compute an
    /// accurate diff and a stable safety hash — the skip-note would make every requested line show as an
    /// addition and hash the note instead of the block.</summary>
    public bool ForceRefresh { get; set; }

    /// <summary>download_plc prompt options (defaults mirror the TIA download dialog:
    /// keep actual values, stop before, start after, consistent blocks only; active
    /// tests are NOT cancelled unless explicitly requested).</summary>
    public bool? KeepActualValues { get; set; }
    public bool? StartAfterDownload { get; set; }
    public bool? StopBeforeDownload { get; set; }
    public bool? ConsistentBlocksOnly { get; set; }
    public bool? AbortActiveTests { get; set; }

    /// <summary>download_plc: PG/PC interface name filter (substring, case-insensitive) —
    /// e.g. "TAP-Windows Adapter V9". Null = automatic ranking.</summary>
    public string? PgPcInterface { get; set; }

    /// <summary>download_plc: auto-compile stale blocks/types (block-scoped) before the
    /// download instead of refusing. Default true.</summary>
    public bool? AutoCompile { get; set; }

    /// <summary>download_plc: "consistent" (whole program, DBs reinitialize) or "changed"
    /// (delta download — only changed blocks transfer, unchanged DBs keep values). Default
    /// "changed".</summary>
    public string? DownloadScope { get; set; }

    /// <summary>download_plc: snapshot global DB values over S7 before the download and
    /// restore them after (the keep-values mechanism around the Openness gap). Default true.</summary>
    public bool? ValueProtect { get; set; }

    /// <summary>get_block_content: DIAGNOSTIC — return the raw tokenized Openness export XML
    /// BEFORE source reconstruction (BlockSourceReconstructor). Used to inspect WHY reconstruction
    /// drops content (e.g. a parameterized STL CALL exporting its parameter pins). Bypasses the
    /// re-read cache and the skip-note so the full raw export is always returned. Not for normal
    /// chat reads — the output is large and unreadable.</summary>
    public bool Raw { get; set; }

    public string? TableName { get; set; }

    public string? FolderPath { get; set; }

    public string? Name { get; set; }

    public string? NewName { get; set; }

    public string? DataType { get; set; }

    public string? LogicalAddress { get; set; }

    public bool? ExternalAccessible { get; set; }

    public bool? ExternalVisible { get; set; }

    public bool? ExternalWritable { get; set; }

    public bool? IsSafety { get; set; }

    public string? Value { get; set; }

    public string? ProjectDirectory { get; set; }

    public string? ProjectName { get; set; }

    public string? Author { get; set; }

    public string? Comment { get; set; }

    public string? TargetDirectory { get; set; }

    public string? TargetName { get; set; }

    public bool ForceRebind { get; set; }

    public bool Rebind { get; set; } = true;

    public string? ArchiveDirectory { get; set; }

    public string? ArchiveName { get; set; }

    public string? ArchiveMode { get; set; }

    public bool SaveBeforeArchive { get; set; } = true;

    public bool SaveBeforeClose { get; set; } = true;

    public string? TypeName { get; set; }

    public int? TiaVersion { get; set; }

    public string? Mode { get; set; }

    public string? ScreenName { get; set; }

    /// <summary>search_code: case-insensitive matching (default true).</summary>
    public bool IgnoreCase { get; set; } = true;

    /// <summary>search_code: lines of context around each match (default 2).</summary>
    public int ContextLines { get; set; } = 2;

    /// <summary>browse_project_tree: max nodes to return per page (pagination). null = whole tree (legacy behavior).</summary>
    public int? MaxNodes { get; set; }

    /// <summary>browse_project_tree: nodes to skip (continuation offset from a previous page's nextSkip). null/0 = start.</summary>
    public int? Skip { get; set; }

    /// <summary>browse_project_tree: max levels to descend (the start level counts as 1). null = unlimited (legacy behavior). Enables the bounded cursor-paged response.</summary>
    public int? Depth { get; set; }

    /// <summary>browse_project_tree: tree path of a node to start the traversal at (e.g. "MyPLC/Blocks"). null = whole tree. Enables the bounded cursor-paged response.</summary>
    public string? StartPath { get; set; }

    /// <summary>browse_project_tree: continuation cursor from a previous page's nextCursor. Enables the bounded cursor-paged response.</summary>
    public string? Cursor { get; set; }

    /// <summary>create_subnet: network type of the subnet to create — "Ethernet" or "Profibus".</summary>
    public string? SubnetNetworkType { get; set; }

    /// <summary>create_subnet/update_subnet: PROFIBUS highest station address (0-126). PROFIBUS-only.</summary>
    public int? SubnetHighestAddress { get; set; }

    /// <summary>create_subnet/update_subnet: PROFIBUS transmission speed (e.g. "Baud187500"). PROFIBUS-only.</summary>
    public string? SubnetTransmissionSpeed { get; set; }

    /// <summary>delete_subnet: delete even though devices are still connected to the subnet
    /// (their interfaces become subnet-less). Without force a non-empty subnet is refused.</summary>
    public bool Force { get; set; }

    /// <summary>read_hardware_config: include per-device-item I/O details (addresses + channels).
    /// Default false keeps the payload byte-identical to earlier versions.</summary>
    public bool IncludeIoDetails { get; set; }

    /// <summary>read_hardware_config: match each channel against the selected PLC's tag tables
    /// (exact absolute-address match; requires the channel's controller association). Implies
    /// IncludeIoDetails. PlcName selects the PLC (required when the project has more than one).</summary>
    public bool IncludeTagMatches { get; set; }
}
