namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalClassificationDto
    {
        public bool PosibleMalaClasificacion { get; set; }
        public string? ClassificationConfidence { get; set; }
        public List<string> CandidateTramites { get; set; } = [];
    }
}
