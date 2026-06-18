namespace MiApp.DTOs.DTOs.Email.Core;

public sealed class RespuestaEnvioCorreoDto
{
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
    public required string EstadoEnvio { get; init; }
    public bool FueIdempotente { get; init; }
}
