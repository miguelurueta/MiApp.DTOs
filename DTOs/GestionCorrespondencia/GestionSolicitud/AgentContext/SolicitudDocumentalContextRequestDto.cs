using System.Text.Json.Serialization;
using System.ComponentModel;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Referencias de consulta; ninguna referencia del cliente concede autorización.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class SolicitudDocumentalContextRequestDto
{
    /// <summary>Solicita texto preparado; false evita consultar el lector textual y retorna fragmentos vacíos.</summary>
    [DefaultValue(true), JsonPropertyName("incluirFragmentos")] public bool IncluirFragmentos { get; init; } = true;
    /// <summary>Reserva compatible del control de resumen; sin productor explícito summary permanece null.</summary>
    [DefaultValue(true), JsonPropertyName("incluirResumen")] public bool IncluirResumen { get; init; } = true;
    /// <summary>Debe permanecer false; solicitar URLs temporales produce un rechazo contractual.</summary>
    [DefaultValue(false), JsonPropertyName("incluirUrlsTemporales")] public bool IncluirUrlsTemporales { get; init; }
    [JsonPropertyName("radicado")] public string? Radicado { get; init; }
    [JsonPropertyName("resolutionSource")] public string? ResolutionSource { get; init; }
    [JsonPropertyName("tipo")] public string? Tipo { get; init; }
    [JsonPropertyName("idRutaWorkflow")] public int? IdRutaWorkflow { get; init; }
    [JsonPropertyName("idTareaWorkflow")] public long? IdTareaWorkflow { get; init; }
    [JsonPropertyName("workflowAccessMode")] public string? WorkflowAccessMode { get; init; }
    [JsonPropertyName("idRespuestaRadicado")] public long? IdRespuestaRadicado { get; init; }
    [JsonPropertyName("limits")] public SolicitudDocumentContextLimitsDto? Limits { get; init; } = new();
}
