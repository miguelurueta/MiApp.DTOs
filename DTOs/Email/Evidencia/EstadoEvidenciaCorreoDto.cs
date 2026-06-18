namespace MiApp.DTOs.DTOs.Email.Evidencia;

public sealed class EstadoEvidenciaCorreoDto
{
    public required string MessageId { get; init; }
    public required string CorrelationId { get; init; }
    public required string EstadoEvidencia { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
    public string? Observacion { get; init; }
}
