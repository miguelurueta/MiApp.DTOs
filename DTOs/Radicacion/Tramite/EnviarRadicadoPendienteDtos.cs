namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public sealed class EnviarRadicadoPendienteRequestDto
    {
        public string? Motivo { get; set; }
    }

    public sealed class EnviarRadicadoPendienteResponseDto
    {
        public long IdEstadoRadicado { get; set; }
        public string? ConsecutivoRadicado { get; set; }
        public int EstadoAnterior { get; set; } = 0;
        public int EstadoActual { get; set; } = 1;
        public bool TieneTramiteDocumentalActivoEstado0 { get; set; } = false;
        public string DestinoPostRegistro { get; set; } = "resumen";
        public string Mensaje { get; set; } = string.Empty;
    }
}
