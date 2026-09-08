namespace MiApp.DTOs.DTOs.DocumentProcessing.Office
{
    public sealed class ResolveOfficeConfigurationRequestDto
    {
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public string? RequestedProfileKey { get; set; }
        public ulong? FileSizeBytes { get; set; }
        public int? PageCount { get; set; }
        public string DefaultDbAlias { get; set; } = string.Empty;
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public sealed class ResolveOfficeConfigurationResponseDto
    {
        public bool Success { get; set; }
        public string Provider { get; set; } = string.Empty;
        public string ProfileKey { get; set; } = string.Empty;
        public long? EngineConfigId { get; set; }
        public long? ProfileConfigId { get; set; }
        public OfficeConfigurationSnapshotDto Snapshot { get; set; } = new();
        public bool UsedFallback { get; set; }
        public string? FallbackReason { get; set; }
        public string? ErrorCode { get; set; }
        public string? UserMessage { get; set; }
    }

    public sealed class CreateOfficeJobRequestDto
    {
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string InputFilePath { get; set; } = string.Empty;
        public string? InputFileHash { get; set; }
        public ulong? InputFileSizeBytes { get; set; }
        public int? PageCount { get; set; }
        public string FileExtension { get; set; } = string.Empty;
        public string? RequestedProfileKey { get; set; }
        public string DefaultDbAlias { get; set; } = string.Empty;
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public sealed class CreateOfficeJobResponseDto
    {
        public long OfficeJobId { get; set; }
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string Status { get; set; } = "prepared";
        public string Provider { get; set; } = string.Empty;
        public string ProfileKey { get; set; } = string.Empty;
        public bool UsedFallback { get; set; }
        public string? ErrorCode { get; set; }
        public string? UserMessage { get; set; }
    }

    public sealed class OfficeConfigurationSnapshotDto
    {
        public string Provider { get; set; } = string.Empty;
        public string ProfileKey { get; set; } = string.Empty;
        public string FileExtensions { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; }
        public int MaxParallelJobs { get; set; }
        public bool EnableTextExtraction { get; set; }
        public bool EnableLegacyConversion { get; set; }
        public int MaxChars { get; set; }
        public ulong? MaxConvertedFileBytes { get; set; }
        public string OutputDocumentMode { get; set; } = "none";
        public string ConversionFailureAction { get; set; } = "fail_job";
        public string ArtifactPolicy { get; set; } = "default";
        public string? LibreOfficeExecutablePath { get; set; }
        public string? ArtifactsRoot { get; set; }
        public bool UsedFallback { get; set; }
        public DateTime ResolvedAt { get; set; }
    }
}
