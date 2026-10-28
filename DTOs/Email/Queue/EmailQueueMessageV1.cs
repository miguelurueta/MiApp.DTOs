namespace MiApp.DTOs.DTOs.Email.Queue;

public sealed class EmailQueueMessageV1
{
    /// <summary>Identifies persisted delivery content, including the resolved company sender.
    /// Consumers must use the outbox snapshot, not current sender configuration.</summary>
    public long IdEmailOutbox { get; set; }
    public string MessageId { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string CodigoProceso { get; set; } = string.Empty;
    public string EntidadNegocio { get; set; } = string.Empty;
    public string IdEntidadNegocio { get; set; } = string.Empty;
    public string NumeroRadicado { get; set; } = string.Empty;
    public string ReferenciaFuncional { get; set; } = string.Empty;
    public string ProveedorEnvio { get; set; } = string.Empty;
    public string TipoEnvio { get; set; } = string.Empty;
    public int RequiereCertificado { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
