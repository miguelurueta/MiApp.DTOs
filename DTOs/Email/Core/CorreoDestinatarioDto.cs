using System.ComponentModel.DataAnnotations;

namespace MiApp.DTOs.DTOs.Email.Core;

public sealed class CorreoDestinatarioDto
{
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public required string Email { get; init; }
    [MaxLength(255)]
    public string? Name { get; init; }
}
