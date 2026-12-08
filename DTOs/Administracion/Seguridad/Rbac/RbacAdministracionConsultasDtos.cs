using System.ComponentModel.DataAnnotations;
namespace MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;

/// <summary>Filtros públicos cerrados; ninguna propiedad selecciona actor, conexión o SQL.</summary>
public sealed class RbacConsultaFiltroDto
{
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
    [StringLength(120)] public string? Buscar { get; set; }
    public bool? Activo { get; set; }
    public bool? RelacionActiva { get; set; }
    [StringLength(80)] public string? Modulo { get; set; }
    [RegularExpression("^(gestion|historico)$")] public string? Origen { get; set; }
    [RegularExpression("^(perfil|usuario_perfil|perfil_permiso)$")] public string? Familia { get; set; }
    public uint? ActorId { get; set; }
    public uint? DestinatarioId { get; set; }
    [StringLength(80)] public string? PerfilCodigo { get; set; }
    public DateTime? DesdeUtc { get; set; }
    public DateTime? HastaUtc { get; set; }
}

/// <summary>Perfil administrativo; no contiene permisos implícitos ni datos personales.</summary>
public sealed class RbacPerfilDto
{
    public uint Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
    public DateTime CreadoEn { get; set; }
    public uint? CreadoPor { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public uint? ActualizadoPor { get; set; }
}

/// <summary>Permiso del catálogo existente; esta entrega no crea códigos.</summary>
public sealed class RbacPermisoDto
{
    public uint Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string Modulo { get; set; } = "";
    public bool Activo { get; set; }
}

/// <summary>Estados de perfil, permiso y enlace separados; no equivale por sí solo a acceso efectivo.</summary>
public sealed class RbacPerfilPermisoDto
{
    public string PerfilCodigo { get; set; } = "";
    public bool PerfilActivo { get; set; }
    public RbacPermisoDto Permiso { get; set; } = new();
    public bool RelacionActiva { get; set; }
    public DateTime AsignadoEn { get; set; }
    public uint? AsignadoPor { get; set; }
}

/// <summary>Miembro de un perfil con identidad mínima y autoría de asignación/revocación independientes.</summary>
public sealed class RbacMiembroDto
{
    public uint UsuarioId { get; set; }
    public string Login { get; set; } = "";
    public bool UsuarioActivo { get; set; }
    public string PerfilCodigo { get; set; } = "";
    public bool PerfilActivo { get; set; }
    public bool RelacionActiva { get; set; }
    public DateTime AsignadoEn { get; set; }
    public uint? AsignadoPor { get; set; }
    public DateTime? RevocadoEn { get; set; }
    public uint? RevocadoPor { get; set; }
}

/// <summary>Asignación de un perfil al destinatario; no confunde destinatario con actor de la consulta.</summary>
public sealed class RbacUsuarioPerfilDto
{
    public uint UsuarioId { get; set; }
    public bool UsuarioActivo { get; set; }
    public RbacPerfilDto Perfil { get; set; } = new();
    public bool RelacionActiva { get; set; }
    public DateTime AsignadoEn { get; set; }
    public uint? AsignadoPor { get; set; }
    public DateTime? RevocadoEn { get; set; }
    public uint? RevocadoPor { get; set; }
}

/// <summary>Permiso administrativo efectivo y todas sus vías activas; no emite token.</summary>
public sealed class RbacPermisoEfectivoDto
{
    public string Codigo { get; set; } = "";
    public IReadOnlyList<string> PerfilesOrigen { get; set; } = Array.Empty<string>();
}

/// <summary>Evento público mínimo con procedencia; excluye motivo privado, key, huella y cuerpos.</summary>
public sealed class RbacEventoDto
{
    public string Origen { get; set; } = "";
    public ulong Id { get; set; }
    public string Familia { get; set; } = "";
    public string Operacion { get; set; } = "";
    public string PerfilCodigo { get; set; } = "";
    public string? PermisoCodigo { get; set; }
    public uint? DestinatarioId { get; set; }
    public uint ActorId { get; set; }
    public string EstadoAnterior { get; set; } = "";
    public string EstadoActual { get; set; } = "";
    public bool CambioAplicado { get; set; }
    public DateTime FechaUtc { get; set; }
    public string CorrelacionEvento { get; set; } = "";
}
