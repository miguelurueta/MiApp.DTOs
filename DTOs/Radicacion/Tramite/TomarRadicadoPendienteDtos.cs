namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public sealed class TomarRadicadoPendienteRequestDto
    {
        public long? IdTareaWorkflow { get; set; }
    }

    public sealed class TomarRadicadoPendienteResponseDto
    {
        public long IdEstadoRadicado { get; set; }
        public long? IdRadicado { get; set; }
        public string ConsecutivoRadicado { get; set; } = string.Empty;
        public long? IdTareaWorkflow { get; set; }
        public int EstadoAnterior { get; set; } = 1;
        public int EstadoActual { get; set; } = 0;
        public bool RequiereGestionDocumental { get; set; } = true;
        public bool TieneTramiteDocumentalActivoEstado0 { get; set; } = true;
        public string DestinoPostRegistro { get; set; } = "documentos";
        public RadicacionPendienteContextoDocumentalDto? ContextoDocumental { get; set; }
        public TomarRadicadoPendienteMetadataOperativaDto MetadataOperativa { get; set; } = new();
    }

    public sealed class TomarRadicadoPendienteMetadataOperativaDto
    {
        public bool WorkflowFueCreado { get; set; }
        public string MetaStatus { get; set; } = "ok";
        public long DurationMs { get; set; }
        public string RequestId { get; set; } = string.Empty;
    }
}
