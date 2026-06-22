namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalContextResponseDto
    {
        public string RequestId { get; set; } = string.Empty;
        public string ContextStatus { get; set; } = "empty";
        public RespuestaHistoricalClassificationDto Clasificacion { get; set; } = new();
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
    }
}
