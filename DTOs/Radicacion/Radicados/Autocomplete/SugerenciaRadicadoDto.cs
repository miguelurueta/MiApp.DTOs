using System.Text.Json.Serialization;
namespace MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete;

/// <summary>Identidad documental y contexto reconocible de una sugerencia; nunca identifica el índice general.</summary>
public sealed class SugerenciaRadicadoDto
{
    [JsonPropertyName("idRadicado")] public long IdRadicado { get; init; }
    [JsonPropertyName("idPlantilla")] public int IdPlantilla { get; init; }
    [JsonPropertyName("radicado")] public string Radicado { get; init; } = string.Empty;
    [JsonPropertyName("label")] public string Label { get; init; } = string.Empty;
    [JsonPropertyName("tipo")] public string Tipo { get; init; } = string.Empty;
    [JsonPropertyName("asunto"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? Asunto { get; init; }
    [JsonPropertyName("remitente"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? Remitente { get; init; }
    [JsonPropertyName("fechaRadicacion"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? FechaRadicacion { get; init; }
}
