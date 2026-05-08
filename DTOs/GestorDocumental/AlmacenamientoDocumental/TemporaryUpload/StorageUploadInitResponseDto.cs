namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageUploadInitResponseDto
    {
        public string RutaTemporalId { get; init; } = string.Empty;
        public string ArchivoTemporalId { get; init; } = string.Empty;
        public int ChunkSizeBytes { get; init; }
        public string Estado { get; init; } = string.Empty;
    }
}
