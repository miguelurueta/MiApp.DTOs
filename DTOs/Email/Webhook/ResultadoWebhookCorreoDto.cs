namespace MiApp.DTOs.DTOs.Email.Webhook;

public sealed class ResultadoWebhookCorreoDto
{
    public string? MessageId { get; init; }
    public string? CorrelationId { get; init; }
    public bool Procesado { get; init; }
    public string? EstadoEnvio { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }
}
