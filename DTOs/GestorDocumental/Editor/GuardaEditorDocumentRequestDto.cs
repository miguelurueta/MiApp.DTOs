namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class GuardaEditorDocumentRequestDto
    {
        public long? DocumentId { get; set; }
        public long? TemplateId { get; set; }
        public int? TemplateVersion { get; set; }
        public string? DocumentTitle { get; set; }
        public string? DocumentHtml { get; set; }
        public string? StatusCode { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
