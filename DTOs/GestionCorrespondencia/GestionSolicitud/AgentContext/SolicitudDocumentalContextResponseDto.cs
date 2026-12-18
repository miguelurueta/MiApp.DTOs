using System.Text.Json.Serialization;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Base contractual de solicitud que conserva el envelope transversal sin duplicar sus identidades.</summary>
public sealed class SolicitudDocumentalContextResponseDto
{
    [JsonPropertyName("agentContext")] public AgentContextEnvelope AgentContext { get; init; } = new();
    [JsonPropertyName("documents")] public List<SolicitudDocumentContextDto> Documents { get; init; } = [];
    [JsonPropertyName("sourceCoverage")] public SolicitudSourceCoverageDto SourceCoverage { get; init; } = new();
    [JsonPropertyName("requestedLimits")] public SolicitudDocumentContextLimitsDto RequestedLimits { get; init; } = new();
}

/// <summary>Cobertura de documentos autorizados evaluados; no publica el total legacy de candidatos.</summary>
public sealed class SolicitudSourceCoverageDto
{
    [JsonPropertyName("inventoryComplete")] public bool InventoryComplete { get; set; }
    [JsonPropertyName("authorizedDocumentsEvaluated")] public int AuthorizedDocumentsEvaluated { get; set; }
    [JsonPropertyName("documentsReturned")] public int DocumentsReturned { get; set; }
    [JsonPropertyName("documentsWithFragments")] public int DocumentsWithFragments { get; set; }
    [JsonPropertyName("unpreparedDocuments")] public int UnpreparedDocuments { get; set; }
}
