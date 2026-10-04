using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.Workflow.Terminar;

/// <summary>
/// HTTP body for a Workflow-task completion. The task, effective user and
/// Normal/Final operation are resolved by the server.
/// </summary>
/// <remarks>
/// Exactly one selection form is allowed: <see cref="IdConector"/> for a manual
/// selection, or both <see cref="PolicyVersion"/> and
/// <see cref="ManagedDestinationPreviewToken"/> for a server-managed destination.
/// The API binds the idempotency key exclusively from the
/// <see cref="WorkflowTerminationHeaders.IdempotencyKey"/> header.
/// </remarks>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CompleteWorkflowTaskRequestDto(
    [property: JsonPropertyName("tokenVersion")] long TokenVersion,
    [property: JsonPropertyName("idConector")] long? IdConector = null,
    [property: JsonPropertyName("policyVersion")] string? PolicyVersion = null,
    [property: JsonPropertyName("managedDestinationPreviewToken")] string? ManagedDestinationPreviewToken = null);

/// <summary>
/// Header names accepted by the Workflow task-termination HTTP contract.
/// </summary>
public static class WorkflowTerminationHeaders
{
    /// <summary>
    /// Mandatory client-generated key used to safely replay an already committed request.
    /// </summary>
    public const string IdempotencyKey = "Idempotency-Key";
}

/// <summary>
/// Reports the non-blocking result of requesting the Workflow-task email.
/// </summary>
public sealed record CompleteWorkflowTaskNotificationDto(
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("codigoAlarma")] string? CodigoAlarma = null,
    [property: JsonPropertyName("idEmailOutbox")] long? IdEmailOutbox = null,
    [property: JsonPropertyName("messageId")] string? MessageId = null,
    [property: JsonPropertyName("correlationId")] string? CorrelationId = null,
    [property: JsonPropertyName("proveedorEnvio")] string? ProveedorEnvio = null,
    [property: JsonPropertyName("tipoEnvio")] string? TipoEnvio = null,
    [property: JsonPropertyName("estadoEnvio")] string? EstadoEnvio = null,
    [property: JsonPropertyName("fueIdempotente")] bool FueIdempotente = false);

/// <summary>
/// Confirms the durable result of a Workflow-task completion.
/// </summary>
public sealed record CompleteWorkflowTaskResponseDto(
    [property: JsonPropertyName("idTareaCerrada")] long IdTareaCerrada,
    [property: JsonPropertyName("idTareaSucesora")] long? IdTareaSucesora,
    [property: JsonPropertyName("radicacionActualizada")] bool RadicacionActualizada,
    [property: JsonPropertyName("modoConsistencia")] WorkflowTransitionConsistencyDto ModoConsistencia,
    [property: JsonPropertyName("idAuditoria")] long? IdAuditoria,
    [property: JsonPropertyName("idEstadoCreado")] long? IdEstadoCreado = null,
    [property: JsonPropertyName("tipo")] string Tipo = "Normal",
    [property: JsonPropertyName("notificacion")] CompleteWorkflowTaskNotificationDto? Notificacion = null);

/// <summary>
/// Consistency mode actually used by the completed transition.
/// </summary>
public enum WorkflowTransitionConsistencyDto
{
    AtomicRequired = 1
}
