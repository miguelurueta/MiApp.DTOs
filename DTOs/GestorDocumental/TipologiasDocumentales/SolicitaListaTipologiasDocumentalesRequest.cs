namespace MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales
{
    public sealed class SolicitaListaTipologiasDocumentalesRequest
    {
        public string Contexto { get; set; } = string.Empty;
        public long? IdExpediente { get; set; }
        public long? IdTipoTramite { get; set; }
        public string? TipoPlantillaTramite { get; set; }
        public long? IdSerie { get; set; }
        public long? IdSubSerie { get; set; }
    }
}
