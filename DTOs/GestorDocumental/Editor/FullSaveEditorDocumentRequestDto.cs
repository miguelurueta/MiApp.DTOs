using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class FullSaveEditorDocumentRequestDto
    {
        public long? DocumentId { get; set; }
        public string? ContextCode { get; set; }
        public long EntityId { get; set; }
        public long? TemplateId { get; set; }
        public int? TemplateVersion { get; set; }
        public string? DocumentTitle { get; set; }
        public string? DocumentHtml { get; set; }
        public string? StatusCode { get; set; }
        public List<string> ImageUids { get; set; } = new();
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
