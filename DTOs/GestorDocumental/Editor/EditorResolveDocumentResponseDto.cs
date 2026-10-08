using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorResolveDocumentResponseDto
    {
        public string Mode { get; set; } = null!; // existing | initial
        public string ContextCode { get; set; } = null!;
        public long EntityId { get; set; }
        public long? DocumentId { get; set; }

        public long? TemplateDefinitionId { get; set; }
        public int? TemplateVersion { get; set; }
        public string? TemplateCode { get; set; }

        public string Html { get; set; } = null!;
        public List<EditorDocumentImageResponseDto> Images { get; set; } = new();
        public Dictionary<string, string?>? TokensResueltos { get; set; }
    }
}
