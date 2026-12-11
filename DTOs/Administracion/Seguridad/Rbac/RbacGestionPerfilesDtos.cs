using System.Text.Json.Serialization;
namespace MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;

/// <summary>Intención cerrada para asignar/revocar o cambiar estado, sin identidad/ámbito del actor.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class RbacCambioEstadoDto
{
    public required string Motivo { get; init; }
    public required string EstadoEsperado { get; init; }
    public required string HuellaImpactoEsperada { get; init; }
}
/// <summary>Creación de perfil vacío e inactivo; no acepta relaciones ni estado inicial arbitrario.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class RbacCrearPerfilDto
{
    public required string Codigo { get; init; }
    public required string Nombre { get; init; }
    public required string? Descripcion { get; init; }
    public required string Motivo { get; init; }
    public required string EstadoEsperado { get; init; }
}
/// <summary>Reemplazo explícito de metadatos con valores anteriores, incluido null distinto de vacío.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class RbacEditarPerfilDto
{
    public required string Nombre { get; init; }
    public required string? Descripcion { get; init; }
    public required string NombreEsperado { get; init; }
    public required string? DescripcionEsperada { get; init; }
    public required string Motivo { get; init; }
    public required string EstadoEsperado { get; init; }
}
/// <summary>Resultado público histórico; Reproducido se refiere a esta petición y los demás valores a la ejecución original.</summary>
public sealed class RbacResultadoGestionDto
{
    public bool CambioAplicado { get; set; }
    public string EstadoAnterior { get; set; } = "";
    public string EstadoActual { get; set; } = "";
    public bool Reproducido { get; set; }
    public int UsuariosAfectados { get; set; }
    public bool RequiereNuevoLogin { get; set; }
}
/// <summary>Resumen de impacto sin listados de personas, claves o huella de solicitud.</summary>
public sealed class RbacImpactoGestionDto
{
    public string Operacion { get; set; } = "";
    public string EstadoAnterior { get; set; } = "";
    public string EstadoActual { get; set; } = "";
    public string HuellaImpacto { get; set; } = "";
    public int UsuariosAfectados { get; set; }
    public bool RequiereNuevoLogin { get; set; }
}
