using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;

public sealed class InstrumentoArchivisticoSerieDto
{
    [JsonPropertyName("idSerie")] public int IdSerie { get; init; }
    [JsonPropertyName("codigoSerie")] public string CodigoSerie { get; init; } = string.Empty;
    [JsonPropertyName("nombreSerie")] public string NombreSerie { get; init; } = string.Empty;
    [JsonPropertyName("idInstrumento")] public int IdInstrumento { get; init; }
    [JsonPropertyName("idArea")] public int? IdArea { get; init; }
    [JsonPropertyName("seleccionable")] public bool Seleccionable { get; init; }
}

public sealed class InstrumentoArchivisticoSubSerieDto
{
    [JsonPropertyName("idSubSerie")] public int IdSubSerie { get; init; }
    [JsonPropertyName("codigoSubSerie")] public string CodigoSubSerie { get; init; } = string.Empty;
    [JsonPropertyName("nombreSubSerie")] public string NombreSubSerie { get; init; } = string.Empty;
    [JsonPropertyName("idSerie")] public int IdSerie { get; init; }
    [JsonPropertyName("idInstrumento")] public int IdInstrumento { get; init; }
    [JsonPropertyName("seleccionable")] public bool Seleccionable { get; init; }
}
