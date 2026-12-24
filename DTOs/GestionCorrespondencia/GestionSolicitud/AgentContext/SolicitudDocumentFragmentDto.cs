using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Fragmento del lector común preparado con procedencia persistida; no fabrica texto, páginas ni identificadores.</summary>
public sealed class SolicitudDocumentFragmentDto
{
    [JsonPropertyName("fragmentId")] public string FragmentId { get; init; } = "";
    /// <summary>Referencia persistida del archivo común que produjo el fragmento; nunca una ruta física.</summary>
    [JsonPropertyName("sourceFileRef")] public string? SourceFileRef { get; init; }
    [JsonPropertyName("page")] public int? Page { get; init; }
    [JsonPropertyName("text")] public string Text { get; init; } = "";
}
