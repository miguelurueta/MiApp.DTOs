namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalContextResponseDto
    {
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEnvelope? AgentContext { get; set; }
        public string RequestId { get; set; } = string.Empty;
        public string ContextStatus { get; set; } = "empty";
        public RespuestaHistoricalClassificationDto Clasificacion { get; set; } = new();
        public List<RespuestaHistoricalSourceDto> Fuentes { get; set; } = [];
        public List<RespuestaHistoricalContextItemDto> Respuestas { get; set; } = [];
        public List<RespuestaHistoricalDocumentContextDto> Documentos { get; set; } = [];
        public List<string> DatosFaltantes { get; set; } = [];
        public List<string> Warnings { get; set; } = [];
        public RespuestaHistoricalContextLimitsDto Limits { get; set; } = new();
        public RespuestaHistoricalSourceCoverageDto SourceCoverage { get; set; } = new();
    }

    public sealed class RespuestaHistoricalContextLimitsDto
    {
        public int MaxRespuestasSolicitado { get; set; }
        public int MaxRespuestasAplicado { get; set; }
        public int MaxDocumentosSolicitado { get; set; }
        public int MaxDocumentosAplicado { get; set; }
        public bool Truncated { get; set; }
    }

    public sealed class RespuestaHistoricalSourceCoverageDto
    {
        public int RespuestasEncontradas { get; set; }
        public int DocumentosEncontrados { get; set; }
        public int DocumentosPendientes { get; set; }
        public int DocumentosFallidos { get; set; }
        public bool UsaSoloReadModel { get; set; } = true;
        public bool Truncated { get; set; }
        public bool FragmentosOmitidos { get; set; }
        public bool ResumenOmitido { get; set; }
        public bool AfirmacionesSinSoporte { get; set; }
    }

    public sealed class RespuestaHistoricalSourceDto
    {
        public string SourceId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string? FragmentId { get; set; }
        public string SourceType { get; set; } = string.Empty;
        public long? IdRespuestaRadicado { get; set; }
        public long? IdDocumento { get; set; }
        public string Usage { get; set; } = "reference";
        public bool Truncated { get; set; }
    }
}
