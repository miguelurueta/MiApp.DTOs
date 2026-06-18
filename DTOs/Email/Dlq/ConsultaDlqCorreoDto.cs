namespace MiApp.DTOs.DTOs.Email.Dlq;

public sealed class ConsultaDlqCorreoDto
{
    public string? CodigoProceso { get; init; }
    public string? EntidadNegocio { get; init; }
    public string? IdEntidadNegocio { get; init; }
    public string? NumeroRadicado { get; init; }
    public string? ReferenciaFuncional { get; init; }
    public string? MessageId { get; init; }
    public string? CorrelationId { get; init; }
    public bool? Reprocesado { get; init; }
}
