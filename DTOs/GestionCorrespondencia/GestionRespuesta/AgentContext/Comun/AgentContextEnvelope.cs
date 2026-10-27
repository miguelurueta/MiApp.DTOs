using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;

public sealed class AgentContextEnvelope
{
    [JsonPropertyName("schemaVersion")] public string SchemaVersion { get; set; } = "agent-context-v1";
    [JsonPropertyName("requestId")] public string RequestId { get; set; } = "";
    [JsonPropertyName("contextRequestId")] public string ContextRequestId { get; set; } = "";
    [JsonPropertyName("contextStatus")] public string ContextStatus { get; set; } = "empty";
    [JsonPropertyName("warnings")] public List<string> Warnings { get; set; } = [];
    [JsonPropertyName("missingData")] public List<string> MissingData { get; set; } = [];
    [JsonPropertyName("limits")] public AgentContextLimits Limits { get; set; } = new();
    [JsonPropertyName("sources")] public List<AgentContextSourceRef> Sources { get; set; } = [];
}
public sealed class AgentContextLimits
{
    [JsonPropertyName("truncated")] public bool Truncated { get; set; }
}
public sealed class AgentContextSourceRef
{
    [JsonPropertyName("sourceType")] public string SourceType { get; set; } = "";
    [JsonPropertyName("stableSourceId")] public string StableSourceId { get; set; } = "";
    [JsonPropertyName("sourceVersion")] public string? SourceVersion { get; set; }
    [JsonPropertyName("extractionRef")] public string? ExtractionRef { get; set; }
    [JsonPropertyName("fragmentId")] public string? FragmentId { get; set; }
    [JsonPropertyName("contextRequestId")] public string ContextRequestId { get; set; } = "";
    [JsonPropertyName("confidence")] public string Confidence { get; set; } = "baja";
    [JsonPropertyName("usage")] public string Usage { get; set; } = "Referencia institucional; no acredita hechos del caso actual.";
}
