namespace MiApp.DTOs.DTOs.Email.Dlq;

public sealed class RespuestaReprocesoDlqCorreoDto
{
    public long IdEmailDlq { get; init; }
    public long IdEmailOutbox { get; init; }
    public required string MessageId { get; init; }
    public required string CorrelationId { get; init; }
    public bool Reprocesado { get; init; }
    public DateTime? ReprocesadoAtUtc { get; init; }
    public string? Estado { get; init; }
}
