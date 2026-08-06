namespace MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;

public sealed class EffectivePermissionDto
{
    public string Code { get; set; } = string.Empty;
}

public sealed class MenuPermissionRequirementDto
{
    public uint MenuId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
}
