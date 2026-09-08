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
        public long? IdTareaWf { get; set; }
        public int? IdRutaWf { get; set; }
        public string? NombreRutaWorkflow { get; set; }
        public string? Radicado { get; set; }
        public string? RadicadoExterno { get; set; }
        public string? Matricula { get; set; }
        public string? NombreGabinete { get; set; }
        public int? VersionContrato { get; set; }
    }
}
