using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Devuelve la identidad y clasificación acreditadas después de la operación.</summary>
public sealed class ActualizarTipologiaDocumentalResponseDto
{
    public long IdDocumento { get; init; }
    public string NombreGabinete { get; init; } = string.Empty;
    public long IdRegistroProduccionDocumental { get; init; }
    public string Contexto { get; init; } = string.Empty;
    public bool CambioAplicado { get; init; }
    public ClasificacionTipologiaDocumentalDto Clasificacion { get; init; } = new();
}

/// <summary>Expresa la clasificación persistida y la ausencia explícita de tipología.</summary>
public sealed class ClasificacionTipologiaDocumentalDto
{
    public long? IdArea { get; init; }
    public string? NombreArea { get; init; }
    public long? IdSerie { get; init; }
    public string? NombreSerie { get; init; }
    public long? IdSubSerie { get; init; }
    public string? NombreSubSerie { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public long? IdTipologiaDocumental { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? DescripcionTipologia { get; init; }
}
