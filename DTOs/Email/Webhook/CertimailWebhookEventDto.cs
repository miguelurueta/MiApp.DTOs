namespace MiApp.DTOs.DTOs.Email.Webhook;

public sealed class CertimailWebhookEventDto
{
    public string? EventId { get; init; }
    public string? MessageId { get; init; }
    public string? CorrelationId { get; init; }
    public string? CertimailMessageId { get; init; }
    public string? Estado { get; init; }
    public DateTime? EventTimeUtc { get; init; }
    public CertimailEvidenceDto? Evidence { get; init; }
}
