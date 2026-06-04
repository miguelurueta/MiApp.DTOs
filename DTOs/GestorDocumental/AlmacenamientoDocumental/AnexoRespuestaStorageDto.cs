namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class AnexoRespuestaStorageDto
    {
        public long IdRespuestaRadicado { get; init; }
        public string? NombreArchivo { get; init; }
        public string? TipoAdjunto { get; init; }
        public string? Observacion { get; init; }
    }
}
