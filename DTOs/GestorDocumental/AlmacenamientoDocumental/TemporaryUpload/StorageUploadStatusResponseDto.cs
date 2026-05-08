using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageUploadStatusResponseDto
    {
        public string Estado { get; init; } = string.Empty;
        public List<int> ChunksRecibidos { get; init; } = new();
        public List<int> ChunksPendientes { get; init; } = new();
        public long TamanoRecibidoBytes { get; init; }
    }
}
