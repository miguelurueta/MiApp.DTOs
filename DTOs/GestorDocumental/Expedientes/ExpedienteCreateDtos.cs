using System.Text.Json.Serialization;
using MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;

namespace MiApp.DTOs.DTOs.GestorDocumental.Expedientes;

public sealed class CatalogoItemDto
{
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("codigo")] public string Codigo { get; init; } = string.Empty;
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
    [JsonPropertyName("activo")] public bool Activo { get; init; }
}

public sealed class TipoExpedienteDto
{
    [JsonPropertyName("idTipoExpediente")] public int IdTipoExpediente { get; init; }
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
    [JsonPropertyName("requiereUnidadConservacion")] public bool RequiereUnidadConservacion { get; init; }
    [JsonPropertyName("activo")] public bool Activo { get; init; }
}

public sealed class TipoUnidadDocumentalDto
{
    [JsonPropertyName("idTipoUnidadDocumental")] public int IdTipoUnidadDocumental { get; init; }
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
}

public sealed class UnidadConservacionDto
{
    [JsonPropertyName("idTipoUnidadConservacion")] public int IdTipoUnidadConservacion { get; init; }
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
    [JsonPropertyName("descripcion")] public string? Descripcion { get; init; }
    [JsonPropertyName("activoParaExpediente")] public bool ActivoParaExpediente { get; init; }
}

public sealed class FondoDto
{
    [JsonPropertyName("idFondo")] public int IdFondo { get; init; }
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
    [JsonPropertyName("activo")] public bool Activo { get; init; }
}

public sealed class OrganigramaDto
{
    [JsonPropertyName("idOrganigrama")] public int IdOrganigrama { get; init; }
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
    [JsonPropertyName("activo")] public bool Activo { get; init; }
}

public sealed class AreaOrganicaDto
{
    [JsonPropertyName("idArea")] public int IdArea { get; init; }
    [JsonPropertyName("idOrganigrama")] public int IdOrganigrama { get; init; }
    [JsonPropertyName("codigo")] public string? Codigo { get; init; }
    [JsonPropertyName("nombre")] public string Nombre { get; init; } = string.Empty;
    [JsonPropertyName("activo")] public bool Activo { get; init; }
}

public sealed class ResponsableGestionDto
{
    [JsonPropertyName("idResponsable")] public int IdResponsable { get; init; }
    [JsonPropertyName("nombreCompleto")] public string NombreCompleto { get; init; } = string.Empty;
    [JsonPropertyName("identificacion")] public string? Identificacion { get; init; }
    [JsonPropertyName("cargo")] public string? Cargo { get; init; }
    [JsonPropertyName("area")] public string? Area { get; init; }
}

public sealed class ExpedienteCreateDefaultsDto
{
    [JsonPropertyName("idOrganigrama")] public int? IdOrganigrama { get; init; }
    [JsonPropertyName("idArea")] public int? IdArea { get; init; }
    [JsonPropertyName("idResponsable")] public int? IdResponsable { get; init; }
    [JsonPropertyName("fechaExtremaInicial")] public DateTime FechaExtremaInicial { get; init; }
}

public sealed class ExpedienteCreateModelDto
{
    [JsonPropertyName("capabilities")] public ExpedienteCapabilitiesDto Capabilities { get; init; } = new();
    [JsonPropertyName("tiposExpediente")] public IReadOnlyList<TipoExpedienteDto> TiposExpediente { get; init; } = [];
    [JsonPropertyName("tiposUnidadDocumental")] public IReadOnlyList<TipoUnidadDocumentalDto> TiposUnidadDocumental { get; init; } = [];
    [JsonPropertyName("unidadesConservacion")] public IReadOnlyList<UnidadConservacionDto> UnidadesConservacion { get; init; } = [];
    [JsonPropertyName("fondos")] public IReadOnlyList<FondoDto> Fondos { get; init; } = [];
    [JsonPropertyName("ciclos")] public IReadOnlyList<CicloArchivoDto> Ciclos { get; init; } = [];
    [JsonPropertyName("organigramas")] public IReadOnlyList<OrganigramaDto> Organigramas { get; init; } = [];
    [JsonPropertyName("areasIniciales")] public IReadOnlyList<AreaOrganicaDto> AreasIniciales { get; init; } = [];
    [JsonPropertyName("instrumentosIniciales")] public IReadOnlyList<InstrumentoArchivisticoDto> InstrumentosIniciales { get; init; } = [];
    [JsonPropertyName("defaults")] public ExpedienteCreateDefaultsDto Defaults { get; init; } = new();
}
