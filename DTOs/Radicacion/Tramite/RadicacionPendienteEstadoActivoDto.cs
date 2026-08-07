namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public sealed class RadicacionPendienteEstadoActivoDto
    {
        public bool TieneActivoEstado0 { get; set; }
        public long? IdEstadoRadicado { get; set; }
        public long? IdRadicado { get; set; }
        public string? ConsecutivoRadicado { get; set; }
        public long? IdTareaWorkflow { get; set; }
        public int? EstadoActual { get; set; }
        public string? Tramite { get; set; }
        public string? Remitente { get; set; }
        public int? PlantillaId { get; set; }
        public int? TipoPlantillaId { get; set; }
        public bool RequiereGestionDocumental { get; set; }
        public bool TieneTramiteDocumentalActivoEstado0 { get; set; }
        public string DestinoPostRegistro { get; set; } = "resumen";
        public RadicacionPendienteContextoDocumentalDto? ContextoDocumental { get; set; }
    }

    public sealed class RadicacionPendienteContextoDocumentalDto
    {
        public long? IdGabinete { get; set; }
        public string? NombreGabinete { get; set; }
        public long? IdTipoTramite { get; set; }
        public string? NombreTramite { get; set; }
        public bool UtilEstadoPendienteRad { get; set; }
        public int? IdRutaWorkflow { get; set; }
        public int? IdRutaWorkflowConfigurada { get; set; }
    }
}
