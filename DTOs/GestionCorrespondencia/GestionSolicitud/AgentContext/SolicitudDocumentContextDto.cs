using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Referencia documental autorizada; la metadata por sí sola no acredita texto preparado.</summary>
public sealed class SolicitudDocumentContextDto
{
    [JsonPropertyName("stableSourceId")] public string StableSourceId { get; init; } = "";
    [JsonPropertyName("sourceVersion")] public string? SourceVersion { get; init; }
    [JsonPropertyName("extractionRef")] public string? ExtractionRef { get; init; }
    [JsonPropertyName("availability")] public string Availability { get; init; } = "pending";
    [JsonPropertyName("availabilityReason")] public string AvailabilityReason { get; init; } = "PREPARED_CONTEXT_NOT_INTEGRATED";
    [JsonPropertyName("summary")] public string? Summary { get; init; }
    [JsonPropertyName("fragments")] public List<SolicitudDocumentFragmentDto> Fragments { get; init; } = [];
}
