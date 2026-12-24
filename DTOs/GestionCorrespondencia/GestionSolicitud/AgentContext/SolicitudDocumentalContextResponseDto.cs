using System.Text.Json.Serialization;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Base contractual de solicitud que conserva el envelope transversal sin duplicar sus identidades.</summary>
public sealed class SolicitudDocumentalContextResponseDto
{
    /// <summary>Versión aditiva del contrato de solicitud; el envelope compartido conserva agent-context-v1.</summary>
    [JsonPropertyName("schemaVersion")] public string SchemaVersion { get; init; } = "solicitud-document-context-v2";
    [JsonPropertyName("agentContext")] public AgentContextEnvelope AgentContext { get; init; } = new();
    [JsonPropertyName("documents")] public List<SolicitudDocumentContextDto> Documents { get; init; } = [];
    [JsonPropertyName("sourceCoverage")] public SolicitudSourceCoverageDto SourceCoverage { get; init; } = new();
    [JsonPropertyName("requestedLimits")] public SolicitudDocumentContextLimitsDto RequestedLimits { get; init; } = new();
}

/// <summary>Cobertura de documentos autorizados evaluados; no publica el total legacy de candidatos.</summary>
public sealed class SolicitudSourceCoverageDto
{
    /// <summary>Documentos del inventario autorizado; nunca incluye candidatos sin permiso.</summary>
    [JsonPropertyName("documentsFound")] public int DocumentsFound { get; set; }
    /// <summary>Fuentes autorizadas en estado ready, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsReady")] public int DocumentsReady { get; set; }
    /// <summary>Fuentes autorizadas en estado pending, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsPending")] public int DocumentsPending { get; set; }
    /// <summary>Fuentes autorizadas en estado processing, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsProcessing")] public int DocumentsProcessing { get; set; }
    /// <summary>Fuentes autorizadas en estado paused, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsPaused")] public int DocumentsPaused { get; set; }
    /// <summary>Fuentes autorizadas en estado excluded, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsExcluded")] public int DocumentsExcluded { get; set; }
    /// <summary>Fuentes autorizadas en estado partial, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsPartial")] public int DocumentsPartial { get; set; }
    /// <summary>Fuentes autorizadas en estado failed, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsFailed")] public int DocumentsFailed { get; set; }
    /// <summary>Fuentes autorizadas en estado unsupported, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsUnsupported")] public int DocumentsUnsupported { get; set; }
    /// <summary>Fuentes autorizadas en estado stale, independientemente del límite de salida.</summary>
    [JsonPropertyName("documentsStale")] public int DocumentsStale { get; set; }
    [JsonPropertyName("inventoryComplete")] public bool InventoryComplete { get; set; }
    [JsonPropertyName("authorizedDocumentsEvaluated")] public int AuthorizedDocumentsEvaluated { get; set; }
    [JsonPropertyName("documentsReturned")] public int DocumentsReturned { get; set; }
    [JsonPropertyName("documentsWithFragments")] public int DocumentsWithFragments { get; set; }
    [JsonPropertyName("unpreparedDocuments")] public int UnpreparedDocuments { get; set; }
}
