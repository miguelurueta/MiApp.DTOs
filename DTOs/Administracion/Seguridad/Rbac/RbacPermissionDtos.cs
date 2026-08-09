namespace MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;

public sealed class EffectivePermissionDto
{
    public string Code { get; set; } = string.Empty;
}

/// <summary>
/// Resultado interno de resolver permisos administrativos para un usuario.
/// <para>
/// <see cref="SourceAvailable"/> permite diferenciar una consulta correcta sin
/// asignaciones de una fuente RBAC no disponible. No es un contrato HTTP.
/// </para>
/// </summary>
public sealed class EffectivePermissionsResolutionDto
{
    public bool SourceAvailable { get; init; }
    public IReadOnlyList<EffectivePermissionDto> Permissions { get; init; } = Array.Empty<EffectivePermissionDto>();
}

public sealed class MenuPermissionRequirementDto
{
    public uint MenuId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
}

/// <summary>
/// Batch resolution for declarative menu visibility. This is an internal
/// service/repository contract and is not exposed by the menu HTTP response.
/// </summary>
public sealed class MenuPermissionResolutionDto
{
    public bool SourceAvailable { get; init; }
    public IReadOnlySet<uint> ProtectedMenuIds { get; init; } = new HashSet<uint>();
    public IReadOnlyList<MenuPermissionRequirementDto> Requirements { get; init; } = Array.Empty<MenuPermissionRequirementDto>();
}
