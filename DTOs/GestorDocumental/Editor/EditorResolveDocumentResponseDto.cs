using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class EditorResolveDocumentResponseDto
    {
        [System.Text.Json.Serialization.JsonPropertyName("mode")]
        public string Mode { get; set; } = null!; // existing | initial
        [System.Text.Json.Serialization.JsonPropertyName("contextCode")]
        public string ContextCode { get; set; } = null!;
        [System.Text.Json.Serialization.JsonPropertyName("entityId")]
        public long EntityId { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("documentId")]
        public long? DocumentId { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("templateDefinitionId")]
        public long? TemplateDefinitionId { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("templateVersion")]
        public int? TemplateVersion { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("templateCode")]
        public string? TemplateCode { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("html")]
        public string Html { get; set; } = null!;
        [System.Text.Json.Serialization.JsonPropertyName("images")]
        public List<EditorDocumentImageResponseDto> Images { get; set; } = new();
        [System.Text.Json.Serialization.JsonPropertyName("tokensResueltos")]
        public Dictionary<string, string?>? TokensResueltos { get; set; }
    }
}
