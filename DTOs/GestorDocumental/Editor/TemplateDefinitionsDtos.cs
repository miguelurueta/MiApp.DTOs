using System;
using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class CreateTemplateDefinitionDto
    {
        public string TemplateCode { get; set; } = null!;
        public string TemplateName { get; set; } = null!;
        public string? ModuleName { get; set; }
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
    }

    public sealed class CreateTemplateVersionDto
    {
        public string TemplateCode { get; set; } = null!;
        public int VersionNumber { get; set; }
        public string TemplateHtml { get; set; } = null!;
        public bool IsPublished { get; set; }
        public string? CreatedBy { get; set; }
    }

    public sealed class TemplateDefinitionDto
    {
        public long TemplateDefinitionId { get; set; }
        public string TemplateCode { get; set; } = null!;
        public string TemplateName { get; set; } = null!;
        public string? ModuleName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public sealed class TemplateVersionDto
    {
        public long TemplateVersionId { get; set; }
        public long TemplateDefinitionId { get; set; }
        public int VersionNumber { get; set; }
        public string TemplateHtml { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public sealed class TemplateDefinitionDetailDto
    {
        public TemplateDefinitionDto Definition { get; set; } = null!;
        public IReadOnlyCollection<TemplateVersionDto> Versions { get; set; } = Array.Empty<TemplateVersionDto>();
    }
}
