using System.Text.Json.Serialization;
namespace MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete;

/// <summary>Página inicial acotada de sugerencias, sin total global de coincidencias.</summary>
public sealed class ResultadoSugerenciasRadicadosDto
{
    [JsonPropertyName("items")] public IReadOnlyList<SugerenciaRadicadoDto> Items { get; init; } = [];
    [JsonPropertyName("hasMore")] public bool HasMore { get; init; }
}
