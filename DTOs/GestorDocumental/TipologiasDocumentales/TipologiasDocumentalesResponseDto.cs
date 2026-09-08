using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales
{
    public sealed class TipologiasDocumentalesResponseDto
    {
        [JsonPropertyName("requiereTipologia")] public bool RequiereTipologia { get; init; }
        [JsonPropertyName("contextoSolicitado")] public string ContextoSolicitado { get; init; } = string.Empty;
        [JsonPropertyName("contextoResuelto")] public string ContextoResuelto { get; init; } = string.Empty;
        [JsonPropertyName("fuenteConfiguracion")] public string FuenteConfiguracion { get; init; } = string.Empty;
        [JsonPropertyName("tipologias")] public IReadOnlyList<TipologiaDocumentalDto> Tipologias { get; init; } = [];
    }

    public sealed class TipologiaDocumentalDto
    {
        [JsonPropertyName("id")] public long Id { get; init; }
        [JsonPropertyName("descripcion")] public string Descripcion { get; init; } = string.Empty;
        [JsonPropertyName("obligatorio")] public bool Obligatorio { get; init; }
        [JsonPropertyName("unico")] public bool Unico { get; init; }
    }
}
