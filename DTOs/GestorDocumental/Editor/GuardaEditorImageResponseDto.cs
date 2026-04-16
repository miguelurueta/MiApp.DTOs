namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class GuardaEditorImageResponseDto
    {
        public long ImageId { get; set; }
        public string ImageUid { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string StorageTypeCode { get; set; } = string.Empty;
        public string? PublicUrl { get; set; }
    }
}
