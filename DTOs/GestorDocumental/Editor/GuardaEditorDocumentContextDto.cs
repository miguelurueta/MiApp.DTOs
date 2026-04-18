namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class GuardaEditorDocumentContextDto
    {
        public long DocumentId { get; set; }
        public string ContextCode { get; set; } = null!;
        public long EntityId { get; set; }
        public string? CreatedBy { get; set; }
    }
}
