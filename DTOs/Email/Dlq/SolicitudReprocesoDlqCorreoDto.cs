namespace MiApp.DTOs.DTOs.Email.Dlq;

public sealed class SolicitudReprocesoDlqCorreoDto
{
    public long IdEmailDlq { get; init; }
    public required string CorrelationId { get; init; }
    public required string ReprocesadoBy { get; init; }
    public string? MotivoReproceso { get; init; }
}
