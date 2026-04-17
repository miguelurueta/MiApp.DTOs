using System;
using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorDocumentDetailResponseDto
    {
        public long DocumentId { get; set; }
        public long? TemplateId { get; set; }
        public int? TemplateVersion { get; set; }
        public string? DocumentTitle { get; set; }
        public string FormatCode { get; set; } = null!;
        public string DocumentHtml { get; set; } = null!;
        public string StatusCode { get; set; } = null!;
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public IReadOnlyCollection<EditorDocumentImageResponseDto> Images { get; set; } = Array.Empty<EditorDocumentImageResponseDto>();
    }
}

