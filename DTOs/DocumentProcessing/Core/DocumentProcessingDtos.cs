namespace MiApp.DTOs.DTOs.DocumentProcessing.Core
{
    public sealed class CreateDocumentProcessingJobRequestDto
    {
        public string Source { get; set; } = string.Empty;
        public string? RutaTemporalId { get; set; }
        public string? ArchivoTemporalId { get; set; }
        public StoredDocumentSourceDto? StoredDocument { get; set; }
        public string? FilePath { get; set; }
        public string? StableSourceId { get; set; }
        public string? RequestedProfileKey { get; set; }
        public IReadOnlyList<string> RequestedOutput { get; set; } = Array.Empty<string>();
        public string Priority { get; set; } = "normal";
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public sealed class StoredDocumentSourceDto
    {
        public string Gabinete { get; set; } = string.Empty;
        public long IdDocumento { get; set; }
        public string? Alias { get; set; }
        public string? StableSourceId { get; set; }
    }

    public sealed class DocumentProcessingJobAcceptedDto
    {
        public long JobId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ProcessorType { get; set; } = string.Empty;
        public bool Accepted { get; set; }
        public string StatusUrl { get; set; } = string.Empty;
    }

    public sealed class DocumentProcessingJobStatusDto
    {
        public long JobId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ProcessorType { get; set; } = string.Empty;
        public long? ProcessorJobId { get; set; }
        public string StableSourceId { get; set; } = string.Empty;
        public IReadOnlyList<string> DeliveryTypes { get; set; } = Array.Empty<string>();
        public DocumentProcessingQualityDto? Quality { get; set; }
        public IReadOnlyList<DocumentProcessingArtifactDto> Artifacts { get; set; } = Array.Empty<DocumentProcessingArtifactDto>();
        public IReadOnlyList<DocumentProcessingErrorDto> Errors { get; set; } = Array.Empty<DocumentProcessingErrorDto>();
    }

    public sealed class DocumentProcessingQualityDto
    {
        public int? TextLength { get; set; }
        public decimal? MeanConfidence { get; set; }
        public bool RequiresReview { get; set; }
    }

    public sealed class DocumentProcessingArtifactDto
    {
        public long ArtifactId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string AccessPolicy { get; set; } = string.Empty;
    }

    public sealed class DocumentProcessingErrorDto
    {
        public string Code { get; set; } = string.Empty;
        public string UserMessage { get; set; } = string.Empty;
    }
}
