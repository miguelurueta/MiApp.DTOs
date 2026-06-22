namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalDocumentContextDto
    {
        public string SourceId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string? FragmentId { get; set; }
        public long IdRespuestaRadicado { get; set; }
        public string SourceType { get; set; } = string.Empty;
        public long? IdDocumento { get; set; }
        public string? Gabinete { get; set; }
        public string ExtractionStatus { get; set; } = "pending";
        public string? SummaryText { get; set; }
        public List<string> Fragmentos { get; set; } = [];
        public int? PageCount { get; set; }
        public int? FragmentCount { get; set; }
    }
}
