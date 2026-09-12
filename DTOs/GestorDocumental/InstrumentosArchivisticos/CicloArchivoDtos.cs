using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;

public sealed class CicloArchivoDto
{
    [JsonPropertyName("idCiclo")]
    public int IdCiclo { get; init; }

    [JsonPropertyName("nombreCiclo")]
    public string NombreCiclo { get; init; } = string.Empty;

    [JsonPropertyName("idInstrumento")]
    public int IdInstrumento { get; init; }

    [JsonPropertyName("idTipoInstrumento")]
    public int IdTipoInstrumento { get; init; }

    [JsonPropertyName("tipoInstrumento")]
    public string TipoInstrumento { get; init; } = string.Empty;
}
