namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorDocumentImageResponseDto
    {
        public long ImageId { get; set; }
        public string ImageUid { get; set; } = null!;
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public long? FileSize { get; set; }
        public string? StoragePath { get; set; }
    }
}

