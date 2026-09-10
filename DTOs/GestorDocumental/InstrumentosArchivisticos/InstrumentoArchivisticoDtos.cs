using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;

public class InstrumentoArchivisticoDto
{
    [JsonPropertyName("idInstrumento")] public int IdInstrumento { get; init; }
    [JsonPropertyName("nombreInstrumento")] public string NombreInstrumento { get; init; } = string.Empty;
    [JsonPropertyName("idTipoInstrumento")] public int IdTipoInstrumento { get; init; }
    [JsonPropertyName("tipoInstrumento")] public string TipoInstrumento { get; init; } = string.Empty;
    [JsonPropertyName("idOrganigrama")] public int? IdOrganigrama { get; init; }
    [JsonPropertyName("activo")] public bool Activo { get; init; }
    [JsonPropertyName("scopeEfectivo")] public string ScopeEfectivo { get; init; } = "ORGANIGRAMA";
}

public sealed class InstrumentoArchivisticoDetalleDto : InstrumentoArchivisticoDto
{
    [JsonPropertyName("descripcion")] public string? Descripcion { get; init; }
}
