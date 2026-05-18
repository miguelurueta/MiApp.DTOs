namespace MiApp.DTOs.DTOs.GestorDocumental.Documentos.VisualizacionDocumento
{
    public sealed class VisualizacionDocumentoResponseDto
    {
        public long IdDocumento { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public string Origen { get; init; } = string.Empty;
        public string UrlTemporal { get; init; } = string.Empty;
        public string? UrlTemporalAbsoluta { get; init; }
        public DateTime ExpiresAt { get; init; }
    }
}
