using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;

/// <summary>Intención cerrada R10/R11: no admite identidad, ámbito ni campos de privilegio del cliente.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class RbacCambioPermisoPerfilDto
{
    public required string Motivo { get; init; }
    public required string EstadoEsperado { get; init; }
}

/// <summary>Resultado durable de la relación permiso-perfil; no expone IDs internos, motivo ni clave.</summary>
public sealed class RbacResultadoPermisoPerfilDto
{
    public string PerfilCodigo { get; set; } = "";
    public string PermisoCodigo { get; set; } = "";
    public string EstadoAnterior { get; set; } = "";
    public string EstadoActual { get; set; } = "";
    public bool CambioAplicado { get; set; }
    public int UsuariosAfectados { get; set; }
    public bool RequiereNuevoLogin { get; set; }
}
