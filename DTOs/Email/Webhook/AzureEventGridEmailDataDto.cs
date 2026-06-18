namespace MiApp.DTOs.DTOs.Email.Webhook;

public sealed class AzureEventGridEmailDataDto
{
    public string? MessageId { get; init; }
    public string? CorrelationId { get; init; }
    public string? Recipient { get; init; }
    public string? DeliveryStatus { get; init; }
    public string? ProviderMessageId { get; init; }
    public DateTime? EventTimeUtc { get; init; }
}
