using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental
{
    public sealed class ContextoDocumentalRadicadoQueryDto
    {
        [JsonPropertyName("sourceModule")]
        public string? SourceModule { get; init; }

        [JsonPropertyName("resolutionSource")]
        public string? ResolutionSource { get; init; }

        [JsonPropertyName("tipo")]
        public string? Tipo { get; init; }

        [JsonPropertyName("idRutaWorkflow")]
        public int? IdRutaWorkflow { get; init; }

        [JsonPropertyName("idTareaWorkflow")]
        public int? IdTareaWorkflow { get; init; }
    }

    public sealed class ContextoDocumentalRadicadoDto
    {
        [JsonPropertyName("radicado")]
        public string Radicado { get; init; } = string.Empty;

        [JsonPropertyName("tipo")]
        public string? Tipo { get; init; }

        [JsonPropertyName("nombreGabinete")]
        public string NombreGabinete { get; init; } = string.Empty;

        [JsonPropertyName("sourceModule")]
        public string SourceModule { get; init; } = string.Empty;

        [JsonPropertyName("codigoImpl")]
        public string CodigoImpl { get; init; } = string.Empty;

        [JsonPropertyName("nombreModulo")]
        public string? NombreModulo { get; init; }

        [JsonPropertyName("campoRadicado")]
        public string? CampoRadicado { get; init; }

        [JsonPropertyName("documentRelationScope")]
        public string? DocumentRelationScope { get; init; }

        [JsonPropertyName("idTareaWorkflow")]
        public int? IdTareaWorkflow { get; init; }

        [JsonPropertyName("businessKey")]
        public string? BusinessKey { get; init; }
    }
}
