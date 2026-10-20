using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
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

public sealed class ExpedienteCreateDefaultsDto
{
    [JsonPropertyName("idOrganigrama")] public int? IdOrganigrama { get; init; }
    [JsonPropertyName("idArea")] public int? IdArea { get; init; }
    [JsonPropertyName("idInstrumento")] public int? IdInstrumento { get; init; }
    [JsonPropertyName("idCiclo")] public int? IdCiclo { get; init; }
    [JsonPropertyName("idTipoExpediente")] public int? IdTipoExpediente { get; init; }
    [JsonPropertyName("idTipoUnidadDocumental")] public int? IdTipoUnidadDocumental { get; init; }
    [JsonPropertyName("idFondo")] public int? IdFondo { get; init; }
    [JsonPropertyName("idUnidadConservacion")] public int? IdUnidadConservacion { get; init; }
    [JsonPropertyName("fechaExtremaInicial")] public DateTime FechaExtremaInicial { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<ExpedienteAutocompleteCampo>))]
public enum ExpedienteAutocompleteCampo
{
    [JsonStringEnumMemberName("nombreExpediente")] NombreExpediente,
    [JsonStringEnumMemberName("aliasExpediente")] AliasExpediente,
    [JsonStringEnumMemberName("nombreResponsable")] NombreResponsable,
    [JsonStringEnumMemberName("identificacionResponsable")] IdentificacionResponsable
}

public sealed class ExpedienteAutocompleteRequestDto
{
    [JsonPropertyName("campo")]
    public ExpedienteAutocompleteCampo Campo { get; init; }

    [Required, StringLength(120, MinimumLength = 2)]
    [JsonPropertyName("texto")]
    public string Texto { get; init; } = string.Empty;

    [Range(1, 20)]
    [JsonPropertyName("limite")]
    public int Limite { get; init; } = 10;
}

public sealed class ExpedienteAutocompleteResponseDto
{
    [JsonPropertyName("campo")] public ExpedienteAutocompleteCampo Campo { get; init; }
    [JsonPropertyName("items")] public IReadOnlyList<ExpedienteAutocompleteItemDto> Items { get; init; } = [];
    [JsonPropertyName("hasMore")] public bool HasMore { get; init; }
}

public sealed class ExpedienteAutocompleteItemDto
{
    [JsonPropertyName("valor")] public string Valor { get; init; } = string.Empty;
    [JsonPropertyName("etiqueta")] public string Etiqueta { get; init; } = string.Empty;
    [JsonPropertyName("nombreResponsable")] public string? NombreResponsable { get; init; }
    [JsonPropertyName("identificacionResponsable")] public string? IdentificacionResponsable { get; init; }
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

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CrearExpedienteRequestDto
{
    [StringLength(70)]
    [JsonPropertyName("nombreExpediente")]
    public string? NombreExpediente { get; init; }

    [JsonPropertyName("temaExpediente")]
    public string? TemaExpediente { get; init; }

    [JsonPropertyName("asuntoExpediente")]
    public string? AsuntoExpediente { get; init; }

    [JsonPropertyName("observacionExpediente")]
    public string? ObservacionExpediente { get; init; }

    [JsonPropertyName("nombreSolicitante")]
    public string? NombreSolicitante { get; init; }

    [StringLength(60)]
    [JsonPropertyName("identificacionSolicitante")]
    public string? IdentificacionSolicitante { get; init; }

    [StringLength(120)]
    [JsonPropertyName("aliasExpediente")]
    public string? AliasExpediente { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idTipoExpediente")]
    public int IdTipoExpediente { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idTipoUnidadDocumental")]
    public int IdTipoUnidadDocumental { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idInstrumento")]
    public int IdInstrumento { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idCiclo")]
    public int IdCiclo { get; init; }

    [JsonPropertyName("idFondo")]
    public int? IdFondo { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idOrganigrama")]
    public int IdOrganigrama { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idArea")]
    public int IdArea { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idSerie")]
    public int IdSerie { get; init; }

    [JsonPropertyName("idSubSerie")]
    public int? IdSubSerie { get; init; }

    [JsonPropertyName("fechaExtremaInicial")]
    public DateTime FechaExtremaInicial { get; init; }

    [JsonPropertyName("fechaExtremaFinal")]
    public DateTime? FechaExtremaFinal { get; init; }

    [Range(0, int.MaxValue)]
    [JsonPropertyName("numeroFolios")]
    public int? NumeroFolios { get; init; }

    [StringLength(255)]
    [JsonPropertyName("nombreResponsable")]
    public string? NombreResponsable { get; init; }

    [StringLength(120)]
    [JsonPropertyName("identificacionResponsable")]
    public string? IdentificacionResponsable { get; init; }

    [JsonPropertyName("idUnidadConservacion")]
    public int? IdUnidadConservacion { get; init; }
}

public sealed class CrearExpedienteResponseDto
{
    [JsonPropertyName("idExpediente")]
    public int IdExpediente { get; init; }

    [JsonPropertyName("codigoUnico")]
    public string CodigoUnico { get; init; } = string.Empty;

    [JsonPropertyName("codigoCorto")]
    public string CodigoCorto { get; init; } = string.Empty;

    [JsonPropertyName("consecutivo")]
    public int Consecutivo { get; init; }

    [JsonPropertyName("aliasExpediente")]
    public string? AliasExpediente { get; init; }

    [JsonPropertyName("fechaRetencionGestion")]
    public DateTime? FechaRetencionGestion { get; init; }

    [JsonPropertyName("fechaRetencionCentral")]
    public DateTime? FechaRetencionCentral { get; init; }
}

public sealed class ExpedienteEditCapabilitiesDto
{
    [JsonPropertyName("puedeEditar")] public bool PuedeEditar { get; init; }
    [JsonPropertyName("puedeCambiarClasificacion")] public bool PuedeCambiarClasificacion { get; init; }
    [JsonPropertyName("puedeCambiarResponsable")] public bool PuedeCambiarResponsable { get; init; }
    [JsonPropertyName("camposSoloLectura")] public IReadOnlyList<string> CamposSoloLectura { get; init; } = [];
    [JsonPropertyName("razonesBloqueo")] public IReadOnlyList<string> RazonesBloqueo { get; init; } = [];
}

public sealed class ExpedienteEditModelDto
{
    [JsonPropertyName("expediente")] public ExpedienteEditDetalleDto Expediente { get; init; } = new();
    [JsonPropertyName("capabilities")] public ExpedienteEditCapabilitiesDto Capabilities { get; init; } = new();
    [JsonPropertyName("tiposExpediente")] public IReadOnlyList<TipoExpedienteDto> TiposExpediente { get; init; } = [];
    [JsonPropertyName("tiposUnidadDocumental")] public IReadOnlyList<TipoUnidadDocumentalDto> TiposUnidadDocumental { get; init; } = [];
    [JsonPropertyName("unidadesConservacion")] public IReadOnlyList<UnidadConservacionDto> UnidadesConservacion { get; init; } = [];
    [JsonPropertyName("fondos")] public IReadOnlyList<FondoDto> Fondos { get; init; } = [];
    [JsonPropertyName("ciclos")] public IReadOnlyList<CicloArchivoDto> Ciclos { get; init; } = [];
    [JsonPropertyName("organigramas")] public IReadOnlyList<OrganigramaDto> Organigramas { get; init; } = [];
    [JsonPropertyName("areasIniciales")] public IReadOnlyList<AreaOrganicaDto> AreasIniciales { get; init; } = [];
    [JsonPropertyName("instrumentosIniciales")] public IReadOnlyList<InstrumentoArchivisticoDto> InstrumentosIniciales { get; init; } = [];
}

/// <summary>
/// Proyección exclusiva de la precarga de edición. Mantiene la forma histórica
/// del detalle anidado sin ampliar el contrato público del endpoint de detalle.
/// </summary>
public sealed class ExpedienteEditDetalleDto
{
    [JsonPropertyName("idExpediente")] public int IdExpediente { get; init; }
    [JsonPropertyName("codigoUnico")] public string CodigoUnico { get; init; } = string.Empty;
    [JsonPropertyName("nombreExpediente")] public string? NombreExpediente { get; init; }
    [JsonPropertyName("aliasExpediente")] public string? AliasExpediente { get; init; }
    [JsonPropertyName("estadoExpediente")] public int EstadoExpediente { get; init; }
    [JsonPropertyName("estadoPublico")] public int EstadoPublico { get; init; }
    [JsonPropertyName("idTipoExpediente")] public int? IdTipoExpediente { get; init; }
    [JsonPropertyName("idTipoUnidadDocumental")] public int? IdTipoUnidadDocumental { get; init; }
    [JsonPropertyName("idInstrumento")] public int? IdInstrumento { get; init; }
    [JsonPropertyName("idCiclo")] public int? IdCiclo { get; init; }
    [JsonPropertyName("idFondo")] public int? IdFondo { get; init; }
    [JsonPropertyName("idOrganigrama")] public int? IdOrganigrama { get; init; }
    [JsonPropertyName("idArea")] public int? IdArea { get; init; }
    [JsonPropertyName("idSerie")] public int? IdSerie { get; init; }
    [JsonPropertyName("idSubSerie")] public int? IdSubSerie { get; init; }
    [JsonPropertyName("fechaExtremaInicial")] public DateTime? FechaExtremaInicial { get; init; }
    [JsonPropertyName("fechaExtremaFinal")] public DateTime? FechaExtremaFinal { get; init; }
    [JsonPropertyName("numeroFolios")] public int? NumeroFolios { get; init; }
    [JsonPropertyName("nombreResponsable")] public string? NombreResponsable { get; init; }
    [JsonPropertyName("identificacionResponsable")] public string? IdentificacionResponsable { get; init; }
    [JsonPropertyName("idUnidadConservacion")] public int? IdUnidadConservacion { get; init; }
    [JsonPropertyName("fechaRetencionGestion")] public DateTime? FechaRetencionGestion { get; init; }
    [JsonPropertyName("fechaRetencionCentral")] public DateTime? FechaRetencionCentral { get; init; }
    [JsonPropertyName("temaExpediente")]
    public string? TemaExpediente { get; init; }

    [JsonPropertyName("asuntoExpediente")]
    public string? AsuntoExpediente { get; init; }

    [JsonPropertyName("observacionExpediente")]
    public string? ObservacionExpediente { get; init; }

    [JsonPropertyName("nombreSolicitante")]
    public string? NombreSolicitante { get; init; }

    [StringLength(60)]
    [JsonPropertyName("identificacionSolicitante")]
    public string? IdentificacionSolicitante { get; init; }

    [JsonPropertyName("paginasDigitalizadas")] public int PaginasDigitalizadas { get; init; }
    [JsonPropertyName("documentosElectronicos")] public int DocumentosElectronicos { get; init; }
    [JsonPropertyName("rowVersion")] public string? RowVersion { get; init; }

    /// <summary>
    /// Conserva compatibilidad fuente durante la integración secuencial entre
    /// MiApp.DTOs y MiApp.Services, incluyendo ambos datos textuales opcionales
    /// del responsable sin reconstruir una identidad relacional.
    /// </summary>
    public static implicit operator ExpedienteEditDetalleDto(ExpedienteDetalleDto source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new ExpedienteEditDetalleDto
        {
            IdExpediente = source.IdExpediente,
            CodigoUnico = source.CodigoUnico,
            NombreExpediente = source.NombreExpediente,
            AliasExpediente = source.AliasExpediente,
            EstadoExpediente = source.EstadoExpediente,
            EstadoPublico = source.EstadoPublico,
            IdTipoExpediente = source.IdTipoExpediente,
            IdTipoUnidadDocumental = source.IdTipoUnidadDocumental,
            IdInstrumento = source.IdInstrumento,
            IdCiclo = source.IdCiclo,
            IdFondo = source.IdFondo,
            IdOrganigrama = source.IdOrganigrama,
            IdArea = source.IdArea,
            IdSerie = source.IdSerie,
            IdSubSerie = source.IdSubSerie,
            FechaExtremaInicial = source.FechaExtremaInicial,
            FechaExtremaFinal = source.FechaExtremaFinal,
            NumeroFolios = source.NumeroFolios,
            NombreResponsable = source.NombreResponsable,
            IdentificacionResponsable = source.IdentificacionResponsable,
            IdUnidadConservacion = source.IdUnidadConservacion,
            FechaRetencionGestion = source.FechaRetencionGestion,
            FechaRetencionCentral = source.FechaRetencionCentral,
            TemaExpediente = source.TemaExpediente,
            AsuntoExpediente = source.AsuntoExpediente,
            ObservacionExpediente = source.ObservacionExpediente,
            NombreSolicitante = source.NombreSolicitante,
            IdentificacionSolicitante = source.IdentificacionSolicitante,
            PaginasDigitalizadas = source.PaginasDigitalizadas,
            DocumentosElectronicos = source.DocumentosElectronicos,
            RowVersion = source.RowVersion
        };
    }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class EditarExpedienteRequestDto
{
    private readonly HashSet<string> _providedFields = new(StringComparer.Ordinal);
    /// <summary>Distinguishes an omitted JSON property from an explicit null.</summary>
    public bool IsProvided(string propertyName) => _providedFields.Contains(propertyName);

    [StringLength(70)]
    [JsonPropertyName("nombreExpediente")]
    public string? NombreExpediente
    {
        get => _nombreExpediente;
        init { _nombreExpediente = value; _providedFields.Add(nameof(NombreExpediente)); }
    }
    private string? _nombreExpediente;

    [JsonPropertyName("temaExpediente")]
    public string? TemaExpediente
    {
        get => _temaExpediente;
        init { _temaExpediente = value; _providedFields.Add(nameof(TemaExpediente)); }
    }
    private string? _temaExpediente;

    [JsonPropertyName("asuntoExpediente")]
    public string? AsuntoExpediente
    {
        get => _asuntoExpediente;
        init { _asuntoExpediente = value; _providedFields.Add(nameof(AsuntoExpediente)); }
    }
    private string? _asuntoExpediente;

    [JsonPropertyName("observacionExpediente")]
    public string? ObservacionExpediente
    {
        get => _observacionExpediente;
        init { _observacionExpediente = value; _providedFields.Add(nameof(ObservacionExpediente)); }
    }
    private string? _observacionExpediente;

    [JsonPropertyName("nombreSolicitante")]
    public string? NombreSolicitante
    {
        get => _nombreSolicitante;
        init { _nombreSolicitante = value; _providedFields.Add(nameof(NombreSolicitante)); }
    }
    private string? _nombreSolicitante;

    [StringLength(60)]
    [JsonPropertyName("identificacionSolicitante")]
    public string? IdentificacionSolicitante
    {
        get => _identificacionSolicitante;
        init { _identificacionSolicitante = value; _providedFields.Add(nameof(IdentificacionSolicitante)); }
    }
    private string? _identificacionSolicitante;

    [StringLength(120)]
    [JsonPropertyName("aliasExpediente")]
    public string? AliasExpediente
    {
        get => _aliasExpediente;
        init { _aliasExpediente = value; _providedFields.Add(nameof(AliasExpediente)); }
    }
    private string? _aliasExpediente;

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idTipoExpediente")]
    public int IdTipoExpediente { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idTipoUnidadDocumental")]
    public int IdTipoUnidadDocumental { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idInstrumento")]
    public int IdInstrumento { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idCiclo")]
    public int IdCiclo { get; init; }

    [JsonPropertyName("idFondo")]
    public int? IdFondo
    {
        get => _idFondo;
        init { _idFondo = value; _providedFields.Add(nameof(IdFondo)); }
    }
    private int? _idFondo;

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idOrganigrama")]
    public int IdOrganigrama { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idArea")]
    public int IdArea { get; init; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("idSerie")]
    public int IdSerie { get; init; }

    [JsonPropertyName("idSubSerie")]
    public int? IdSubSerie
    {
        get => _idSubSerie;
        init { _idSubSerie = value; _providedFields.Add(nameof(IdSubSerie)); }
    }
    private int? _idSubSerie;

    [JsonPropertyName("fechaExtremaInicial")]
    public DateTime FechaExtremaInicial { get; init; }

    [JsonPropertyName("fechaExtremaFinal")]
    public DateTime? FechaExtremaFinal
    {
        get => _fechaExtremaFinal;
        init { _fechaExtremaFinal = value; _providedFields.Add(nameof(FechaExtremaFinal)); }
    }
    private DateTime? _fechaExtremaFinal;

    [Range(0, int.MaxValue)]
    [JsonPropertyName("numeroFolios")]
    public int? NumeroFolios
    {
        get => _numeroFolios;
        init { _numeroFolios = value; _providedFields.Add(nameof(NumeroFolios)); }
    }
    private int? _numeroFolios;

    [StringLength(255)]
    [JsonPropertyName("nombreResponsable")]
    public string? NombreResponsable
    {
        get => _nombreResponsable;
        init { _nombreResponsable = value; _providedFields.Add(nameof(NombreResponsable)); }
    }
    private string? _nombreResponsable;

    [StringLength(120)]
    [JsonPropertyName("identificacionResponsable")]
    public string? IdentificacionResponsable
    {
        get => _identificacionResponsable;
        init { _identificacionResponsable = value; _providedFields.Add(nameof(IdentificacionResponsable)); }
    }
    private string? _identificacionResponsable;

    [JsonPropertyName("idUnidadConservacion")]
    public int? IdUnidadConservacion
    {
        get => _idUnidadConservacion;
        init { _idUnidadConservacion = value; _providedFields.Add(nameof(IdUnidadConservacion)); }
    }
    private int? _idUnidadConservacion;

    /// <summary>
    /// Token opaco y obligatorio de concurrencia obtenido desde edit-model.
    /// </summary>
    [Required, StringLength(128, MinimumLength = 1)]
    [JsonPropertyName("rowVersion")]
    public string RowVersion { get; init; } = string.Empty;
}

public sealed class EditarExpedienteResponseDto
{
    [JsonPropertyName("idExpediente")]
    public int IdExpediente { get; init; }

    [JsonPropertyName("codigoUnico")]
    public string CodigoUnico { get; init; } = string.Empty;

    [JsonPropertyName("actualizado")]
    public bool Actualizado { get; init; }
}
