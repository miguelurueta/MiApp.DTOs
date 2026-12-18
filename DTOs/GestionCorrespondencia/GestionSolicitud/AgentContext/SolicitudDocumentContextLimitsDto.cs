using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Presupuestos de salida; no controlan filtros, alias ni autorización.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class SolicitudDocumentContextLimitsDto
{
    [JsonPropertyName("maxDocuments")] public int MaxDocuments { get; init; } = 20;
    [JsonPropertyName("maxFragmentsPerDocument")] public int MaxFragmentsPerDocument { get; init; } = 5;
    [JsonPropertyName("maxCharacters")] public int MaxCharacters { get; init; } = 20000;
}
