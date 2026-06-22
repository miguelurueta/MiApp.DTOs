namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalContextRequestDto
    {
        public string? TramiteDocumento { get; set; }
        public string? Radicado { get; set; }
        public long? IdTareaWf { get; set; }
        public long? IdRespuestaRadicado { get; set; }
        public int? MaxRespuestas { get; set; }
        public int? MaxDocumentos { get; set; }
        public bool IncluirResumen { get; set; } = true;
        public bool IncluirFragmentos { get; set; } = true;
        public bool IncluirUrlsTemporales { get; set; } = false;
        public string? Modo { get; set; } = "contexto";
    }
}
