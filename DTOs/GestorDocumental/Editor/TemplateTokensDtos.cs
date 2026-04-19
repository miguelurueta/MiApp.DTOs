using System;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class TemplateTokenDto
    {
        public long TemplateTokenId { get; set; }
        public long TemplateDefinitionId { get; set; }
        public string TokenCode { get; set; } = null!;
        public string? TokenLabel { get; set; }
        public string SourceType { get; set; } = null!;
        public string SourceKey { get; set; } = null!;
        public bool IsRequired { get; set; }
        public bool IsEditable { get; set; }
        public string? DefaultValue { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
