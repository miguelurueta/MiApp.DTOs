namespace MiApp.DTOs.DTOs.Email.Webhook;

public sealed class AzureEventGridEmailEventDto
{
    public string? Id { get; init; }
    public string? EventType { get; init; }
    public string? Subject { get; init; }
    public DateTime? EventTimeUtc { get; init; }
    public AzureEventGridEmailDataDto? Data { get; init; }
}
