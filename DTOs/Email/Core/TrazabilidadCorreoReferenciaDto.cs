namespace MiApp.DTOs.DTOs.Email.Core;

public sealed class TrazabilidadCorreoReferenciaDto
{
    public required string CodigoProceso { get; init; }
    public required string EntidadNegocio { get; init; }
    public required string IdEntidadNegocio { get; init; }
    public string? NumeroRadicado { get; init; }
    public string? ReferenciaFuncional { get; init; }
    public string? MessageId { get; init; }
    public required string CorrelationId { get; init; }
}
