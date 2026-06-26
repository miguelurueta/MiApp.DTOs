namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Indexacion
{
    public sealed class RespuestaHistoricalBackfillRequestDto
    {
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public int BatchSize { get; set; } = 500;
        public string? TramiteDocumento { get; set; }
        public bool Force { get; set; }
        public bool DryRun { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalReindexRequestDto
    {
        public long IdRespuestaRadicado { get; set; }
        public bool Force { get; set; }
        public bool IncludeDocuments { get; set; } = true;
        public bool IncludeAttachments { get; set; } = true;
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalReconcileRequestDto
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public int MaxRegistros { get; set; } = 10000;
        public bool DryRun { get; set; } = true;
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalRetryFailedRequestDto
    {
        public int MaxRegistros { get; set; } = 500;
        public string? ErrorCode { get; set; }
        public string? Scope { get; set; }
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public List<string> StableSourceIds { get; set; } = [];
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalDocumentExtractionRunRequestDto
    {
        public long? IdRespuestaRadicado { get; set; }
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public List<string> StableSourceIds { get; set; } = [];
        public List<string> Estados { get; set; } = [];
        public int MaxDocumentos { get; set; } = 20;
        public int BatchSize { get; set; } = 20;
        public long MaxFileBytes { get; set; } = 10 * 1024 * 1024;
        public int MaxExtractedChars { get; set; } = 120000;
        public int FragmentMaxChars { get; set; } = 2000;
        public int MaxFragments { get; set; } = 80;
        public bool IncludeOcr { get; set; }
        public string? OcrProvider { get; set; }
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalDocumentExtractionRunResponseDto
    {
        public string RequestId { get; set; } = string.Empty;
        public string OperationId { get; set; } = string.Empty;
        public string Status { get; set; } = "completed";
        public string Mode { get; set; } = "document_extraction";
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public int Requested { get; set; }
        public int Processed { get; set; }
        public int Ready { get; set; }
        public int PendingOcr { get; set; }
        public int Unsupported { get; set; }
        public int Failed { get; set; }
        public int Skipped { get; set; }
        public int FragmentCount { get; set; }
        public int OcrProcessed { get; set; }
        public int OcrReady { get; set; }
        public int OcrPending { get; set; }
        public int OcrFailed { get; set; }
        public long DurationMs { get; set; }
        public List<RespuestaHistoricalDocumentExtractionRunItemDto> Items { get; set; } = [];
        public List<string> Warnings { get; set; } = [];
    }

    public sealed class RespuestaHistoricalDocumentExtractionRunItemDto
    {
        public string StableSourceId { get; set; } = string.Empty;
        public long? IdRespuestaRadicado { get; set; }
        public long IdDocumento { get; set; }
        public string Gabinete { get; set; } = string.Empty;
        public string? Extension { get; set; }
        public string ExtractionStatus { get; set; } = string.Empty;
        public string? ErrorCode { get; set; }
        public int FragmentCount { get; set; }
        public bool OcrAttempted { get; set; }
        public string? OcrProvider { get; set; }
        public decimal? OcrMeanConfidence { get; set; }
    }

    public sealed class RespuestaHistoricalIndexacionOperationResponseDto
    {
        public string RequestId { get; set; } = string.Empty;
        public string OperationId { get; set; } = string.Empty;
        public string Status { get; set; } = "accepted";
        public string Mode { get; set; } = string.Empty;
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public int Processed { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
        public int Stale { get; set; }
        public RespuestaHistoricalIndexacionCheckpointDto Checkpoint { get; set; } = new();
        public List<string> Warnings { get; set; } = [];
        public List<string> Errors { get; set; } = [];
    }

    public sealed class RespuestaHistoricalIndexacionCheckpointDto
    {
        public string? Previous { get; set; }
        public string? Current { get; set; }
    }

    public sealed class RespuestaHistoricalIndexacionStatusResponseDto
    {
        public string RequestId { get; set; } = string.Empty;
        public RespuestaHistoricalIndexacionCheckpointDto UltimoCheckpoint { get; set; } = new();
        public string ModoActual { get; set; } = "by_id";
        public string Capacidad { get; set; } = "insert_only";
        public int OperacionesRecientes { get; set; }
        public int Pendientes { get; set; }
        public int Fallidos { get; set; }
        public int Stale { get; set; }
        public string? LagIndexacion { get; set; }
        public long DuracionPromedioMsPorLote { get; set; }
        public List<RespuestaHistoricalIndexacionOperationSummaryDto> RecentOperations { get; set; } = [];
        public List<string> RecentSanitizedErrors { get; set; } = [];
        public int Documentos { get; set; }
        public int DocumentosPendientes { get; set; }
        public int DocumentosListos { get; set; }
        public int DocumentosFallidos { get; set; }
        public int DocumentosPendientesOcr { get; set; }
        public int DocumentosNoSoportados { get; set; }
        public int DocumentosOmitidos { get; set; }
        public int Fragmentos { get; set; }
        public int FragmentosPersistidos { get; set; }
        public List<RespuestaHistoricalIndexacionDocumentStatusDto> DocumentosPorEstado { get; set; } = [];
    }

    public sealed class RespuestaHistoricalIndexacionOperationSummaryDto
    {
        public string OperationId { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
    }

    public sealed class RespuestaHistoricalIndexacionStatusRequestDto
    {
        public long? IdRespuestaRadicado { get; set; }
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public List<string> StableSourceIds { get; set; } = [];
        public List<string> Estados { get; set; } = [];
        public int MaxDocumentos { get; set; } = 1000;
    }

    public sealed class RespuestaHistoricalIndexacionDocumentStatusDto
    {
        public string Estado { get; set; } = string.Empty;
        public int Total { get; set; }
    }
}
