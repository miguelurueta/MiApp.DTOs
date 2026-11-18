using System.Text.Json.Serialization;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete;

/// <summary>Solicitud pública de búsqueda literal dentro de la plantilla seleccionada.</summary>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed class SolicitudSugerenciasRadicadosDto
{
    [Required, JsonPropertyName("idPlantilla")] public long? IdPlantilla { get; set; }
    [Required, JsonPropertyName("texto")] public string? Texto { get; set; }
    [Required, JsonPropertyName("tipo")] public string? Tipo { get; set; }
    [Range(1, 20), DefaultValue(10), JsonPropertyName("limite")] public int Limite { get; set; } = 10;
}
