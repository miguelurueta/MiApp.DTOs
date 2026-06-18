namespace MiApp.DTOs.DTOs.Email.Evidencia;

public sealed class CertimailEvidenceDto
{
    public required string MessageId { get; init; }
    public required string CorrelationId { get; init; }
    public string? CertimailMessageId { get; init; }
    public string? RutaAcusePdf { get; init; }
    public string? RutaCadenaCustodiaXml { get; init; }
    public string? HashAcusePdf { get; init; }
    public string? HashCadenaCustodiaXml { get; init; }
    public string? EstadoEvidencia { get; init; }
    public DateTime? FechaEnvioUtc { get; init; }
    public DateTime? FechaEntregaUtc { get; init; }
    public DateTime? FechaAperturaUtc { get; init; }
    public DateTime? FechaEstampadoLegalUtc { get; init; }
}
