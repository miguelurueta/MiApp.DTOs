namespace MiApp.DTOs.DTOs.Email.Evidencia;

public sealed class ResultadoEvidenciaCorreoDto
{
    public required string MessageId { get; init; }
    public required string CorrelationId { get; init; }
    public required string EstadoEvidencia { get; init; }
    public bool Completa { get; init; }
    public CertimailEvidenceDto? Evidencia { get; init; }
}
