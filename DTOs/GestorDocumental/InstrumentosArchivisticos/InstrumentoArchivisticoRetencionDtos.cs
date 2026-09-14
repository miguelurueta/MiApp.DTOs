using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;

public sealed class InstrumentoArchivisticoRetencionDto
{
    [JsonPropertyName("idInstrumento")]
    public int IdInstrumento { get; init; }

    [JsonPropertyName("idTipoInstrumento")]
    public int IdTipoInstrumento { get; init; }

    [JsonPropertyName("tipoInstrumento")]
    public string TipoInstrumento { get; init; } = string.Empty;

    [JsonPropertyName("idSerie")]
    public int IdSerie { get; init; }

    [JsonPropertyName("idSubSerie")]
    public int? IdSubSerie { get; init; }

    [JsonPropertyName("fechaBase")]
    public DateTime FechaBase { get; init; }

    [JsonPropertyName("fechaRetencionGestion")]
    public DateTime? FechaRetencionGestion { get; init; }

    [JsonPropertyName("fechaRetencionCentral")]
    public DateTime? FechaRetencionCentral { get; init; }

    [JsonPropertyName("warnings")]
    public List<string> Warnings { get; init; } = [];
}
