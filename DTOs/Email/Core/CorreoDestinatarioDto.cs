namespace MiApp.DTOs.DTOs.Email.Core;

public sealed class CorreoDestinatarioDto
{
    public required string Email { get; init; }
    public string? Name { get; init; }
}
