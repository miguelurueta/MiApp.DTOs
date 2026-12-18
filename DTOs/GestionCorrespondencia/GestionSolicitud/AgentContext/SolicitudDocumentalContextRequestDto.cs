using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Referencias de consulta; ninguna referencia del cliente concede autorización.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class SolicitudDocumentalContextRequestDto
{
    [JsonPropertyName("radicado")] public string? Radicado { get; init; }
    [JsonPropertyName("resolutionSource")] public string? ResolutionSource { get; init; }
    [JsonPropertyName("tipo")] public string? Tipo { get; init; }
    [JsonPropertyName("idRutaWorkflow")] public int? IdRutaWorkflow { get; init; }
    [JsonPropertyName("idTareaWorkflow")] public long? IdTareaWorkflow { get; init; }
    [JsonPropertyName("workflowAccessMode")] public string? WorkflowAccessMode { get; init; }
    [JsonPropertyName("idRespuestaRadicado")] public long? IdRespuestaRadicado { get; init; }
    [JsonPropertyName("limits")] public SolicitudDocumentContextLimitsDto? Limits { get; init; } = new();
}
