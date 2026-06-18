namespace MiApp.DTOs.DTOs.Email.Webhook;

public sealed class CertimailEvidenceDto
{
    public string? CertimailMessageId { get; init; }
    public string? RutaAcusePdf { get; init; }
    public string? RutaCadenaCustodiaXml { get; init; }
    public string? HashAcusePdf { get; init; }
    public string? HashCadenaCustodiaXml { get; init; }
    public DateTime? FechaEstampadoLegalUtc { get; init; }
}
