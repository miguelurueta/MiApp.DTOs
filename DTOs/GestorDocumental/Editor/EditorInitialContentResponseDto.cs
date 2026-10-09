using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorInitialContentResponseDto
    {
        public long IdTareaWf { get; set; }
        public long EntityId { get; set; }
        public string ContextCode { get; set; } = null!;
        public long TemplateDefinitionId { get; set; }
        public string TemplateCode { get; set; } = null!;
        public int TemplateVersion { get; set; }
        public string HtmlInicial { get; set; } = null!;
        public Dictionary<string, string?> TokensResueltos { get; set; } = new();
    }
}
