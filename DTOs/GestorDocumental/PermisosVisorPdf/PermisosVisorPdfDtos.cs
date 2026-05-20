namespace MiApp.DTOs.DTOs.GestorDocumental.PermisosVisorPdf
{
    public sealed class VisorPdfPermissionsResponseDto
    {
        public string CodigoImplementacion { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
        public Dictionary<string, bool> Permissions { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> Sources { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }

    public sealed class UpsertUserOverridesRequestDto
    {
        public List<PermissionOverrideItemDto> Overrides { get; set; } = [];
    }

    public sealed class PermissionOverrideItemDto
    {
        public string CodigoPermiso { get; set; } = string.Empty;
        public int Permitido { get; set; }
        public string? Motivo { get; set; }
    }

    public sealed class SimpleOperationResultDto
    {
        public string CodigoImplementacion { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
        public int? Procesados { get; set; }
    }
}
