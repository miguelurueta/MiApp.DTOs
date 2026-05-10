namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageUploadInitRequestDto
    {
        public required string NombreOriginal { get; init; }
        public long TamanoBytes { get; init; }
        public required string Extension { get; init; }
        public string? HashSha256Esperado { get; init; }
        public int NumeroChunks { get; init; }
    }
}
