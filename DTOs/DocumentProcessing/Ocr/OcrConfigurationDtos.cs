namespace MiApp.DTOs.DTOs.DocumentProcessing.Ocr
{
    public sealed class ResolveOcrConfigurationRequestDto
    {
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public string SourceKind { get; set; } = string.Empty;
        public string? RequestedProfileKey { get; set; }
        public ulong? FileSizeBytes { get; set; }
        public int? PageCount { get; set; }
        public string DefaultDbAlias { get; set; } = string.Empty;
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public sealed class ResolveOcrConfigurationResponseDto
    {
        public bool Success { get; set; }
        public string Provider { get; set; } = string.Empty;
        public string ProfileKey { get; set; } = string.Empty;
        public long? EngineConfigId { get; set; }
        public long? ProfileConfigId { get; set; }
        public OcrConfigurationSnapshotDto Snapshot { get; set; } = new();
        public bool UsedFallback { get; set; }
        public string? FallbackReason { get; set; }
        public string? ErrorCode { get; set; }
        public string? UserMessage { get; set; }
    }

    public sealed class CreateOcrJobRequestDto
    {
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string InputFilePath { get; set; } = string.Empty;
        public string? InputFileHash { get; set; }
        public ulong? InputFileSizeBytes { get; set; }
        public int? PageCount { get; set; }
        public string FileExtension { get; set; } = string.Empty;
        public string SourceKind { get; set; } = string.Empty;
        public string? RequestedProfileKey { get; set; }
        public string DefaultDbAlias { get; set; } = string.Empty;
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public sealed class CreateOcrJobResponseDto
    {
        public long OcrJobId { get; set; }
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string Status { get; set; } = "prepared";
        public string Provider { get; set; } = string.Empty;
        public string ProfileKey { get; set; } = string.Empty;
        public bool UsedFallback { get; set; }
        public string? ErrorCode { get; set; }
        public string? UserMessage { get; set; }
    }

    public sealed class OcrConfigurationSnapshotDto
    {
        public string Provider { get; set; } = string.Empty;
        public string ProfileKey { get; set; } = string.Empty;
        public string SourceKind { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; }
        public bool ForceOcr { get; set; }
        public bool RedoOcr { get; set; }
        public bool SkipText { get; set; }
        public bool Deskew { get; set; }
        public int OptimizeLevel { get; set; }
        public int MinTextLength { get; set; }
        public decimal MinMeanConfidence { get; set; }
        public string OutputPdfMode { get; set; } = "pdf";
        public string? PdfaVersion { get; set; }
        public bool ValidatePdfa { get; set; }
        public string PdfaFailureAction { get; set; } = "fallback_pdf";
        public bool UsedFallback { get; set; }
        public DateTime ResolvedAt { get; set; }
    }
}
