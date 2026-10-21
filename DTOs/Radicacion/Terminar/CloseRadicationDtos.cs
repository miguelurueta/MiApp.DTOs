using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace MiApp.DTOs.DTOs.Radicacion.Terminar;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CloseRadicationRequestDto
{
    [Required, StringLength(64)]
    public string? PolicyVersion { get; init; }
    public bool Confirmed { get; init; }
}

public sealed record CloseRadicationResponseDto(long IdEstadoRadicado, int PreviousState,
    int CurrentState, DateTime ClosedAtUtc, bool Replayed, long AuditId);
