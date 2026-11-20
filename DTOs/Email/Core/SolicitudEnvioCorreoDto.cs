using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MiApp.DTOs.DTOs.Email.Core;

public sealed class SolicitudEnvioCorreoDto
{
    /// <summary>Opaque references prepared for this authenticated user/company and business operation. No paths or URLs.</summary>
    public IReadOnlyList<string> Adjuntos { get; init; } = Array.Empty<string>();
    public required string CodigoProceso { get; init; }
    public required string EntidadNegocio { get; init; }
    public required string IdEntidadNegocio { get; init; }
    public string? NumeroRadicado { get; init; }
    public string? ReferenciaFuncional { get; init; }
    public required string CorrelationId { get; init; }
    [Required]
    [MaxLength(180)]
    public required string IdempotencyKey { get; init; }
    /// <summary>Optional selector of an active sender belonging to the authenticated company.</summary>
    public string? FromEmail { get; init; }
    /// <summary>Legacy input; dispatch uses nombre_remitente from company configuration.</summary>
    public string? FromName { get; init; }
    public required IReadOnlyList<CorreoDestinatarioDto> To { get; init; }
    public IReadOnlyList<CorreoDestinatarioDto> Cc { get; init; } = new List<CorreoDestinatarioDto>();
    public IReadOnlyList<CorreoDestinatarioDto> Bcc { get; init; } = new List<CorreoDestinatarioDto>();
    public required string Subject { get; init; }
    public string? HtmlBody { get; init; }
    public string? TextBody { get; init; }
    public string? ProveedorEnvio { get; init; }
    public string? TipoEnvio { get; init; }
    public bool RequiereCertificado { get; init; }
}
