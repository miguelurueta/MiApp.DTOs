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
        public bool Force { get; set; }
        public string? Reason { get; set; }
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
}
