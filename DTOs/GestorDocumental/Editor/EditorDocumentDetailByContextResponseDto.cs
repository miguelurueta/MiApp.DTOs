using System;
using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorDocumentContextResponseDto
    {
        public long ContextId { get; set; }
        public long ContextDefinitionId { get; set; }
        public string ContextCode { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public string RelationType { get; set; } = null!;
        public long EntityId { get; set; }
    }

    public sealed class EditorDocumentDetailByContextResponseDto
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
        public EditorDocumentContextResponseDto? Context { get; set; }
    }
}
