namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorDocumentImageResponseDto
    {
        [System.Text.Json.Serialization.JsonPropertyName("imageId")]
        public long ImageId { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("imageUid")]
        public string ImageUid { get; set; } = null!;
        [System.Text.Json.Serialization.JsonPropertyName("fileName")]
        public string? FileName { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("contentType")]
        public string? ContentType { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("fileSize")]
        public long? FileSize { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("storagePath")]
        public string? StoragePath { get; set; }
    }
}

