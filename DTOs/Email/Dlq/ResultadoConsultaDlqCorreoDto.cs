namespace MiApp.DTOs.DTOs.Email.Dlq;

public sealed class ResultadoConsultaDlqCorreoDto
{
    public long IdEmailDlq { get; init; }
    public long IdEmailOutbox { get; init; }
    public required string MessageId { get; init; }
    public required string CorrelationId { get; init; }
    public required string CodigoProceso { get; init; }
    public required string EntidadNegocio { get; init; }
    public required string IdEntidadNegocio { get; init; }
    public string? NumeroRadicado { get; init; }
    public string? ReferenciaFuncional { get; init; }
    public required string ProveedorEnvio { get; init; }
    public required string TipoEnvio { get; init; }
    public int Intento { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }
    public DateTime FallidoAtUtc { get; init; }
    public bool Reprocesado { get; init; }
    public DateTime? ReprocesadoAtUtc { get; init; }
    public string? ReprocesadoBy { get; init; }
}
