using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Contrato de un fragmento futuro del lector preparado; esta fase no fabrica texto ni identificadores.</summary>
public sealed class SolicitudDocumentFragmentDto
{
    [JsonPropertyName("fragmentId")] public string FragmentId { get; init; } = "";
    [JsonPropertyName("page")] public int? Page { get; init; }
    [JsonPropertyName("text")] public string Text { get; init; } = "";
}
