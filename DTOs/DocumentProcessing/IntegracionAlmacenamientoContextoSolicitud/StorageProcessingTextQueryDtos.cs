using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Selecciona fragmentos de un documento sin provocar extracción.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class StorageProcessingTextQueryDto
{
    /// <summary>Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada.</summary>
    [Required]
    [StringLength(80)]
    [RegularExpression(StorageProcessingDtoRules.PatronGabinete)]
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }

    /// <summary>Archivo lógico del manifiesto opcional; no es una ruta.</summary>
    [Range(typeof(long), "1", "9223372036854775807")]
    [JsonPropertyName("fileId")]
    public long? FileId { get; init; }

    /// <summary>Página pública contada desde uno.</summary>
    [Range(1, int.MaxValue)]
    [JsonPropertyName("page")]
    public int Page { get; init; } = 1;

    /// <summary>Cantidad máxima de elementos de la página.</summary>
    [Range(1, 100)]
    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; } = 25;
}

/// <summary>Consulta literal y paginada de un único gabinete acreditado.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class StorageProcessingSearchQueryDto : IValidatableObject
{
    /// <summary>Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada.</summary>
    [Required]
    [StringLength(80)]
    [RegularExpression(StorageProcessingDtoRules.PatronGabinete)]
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }

    /// <summary>Texto literal; se valida longitud tras quitar espacios exteriores.</summary>
    [Required]
    [StringLength(200,MinimumLength=3)]
    [JsonPropertyName("query")]
    public string? Query { get; init; }

    /// <summary>Documento opcional que restringe la búsqueda.</summary>
    [Range(typeof(long), "1", "9223372036854775807")]
    [JsonPropertyName("documentId")]
    public long? DocumentId { get; init; }

    /// <summary>Página pública contada desde uno.</summary>
    [Range(1, int.MaxValue)]
    [JsonPropertyName("page")]
    public int Page { get; init; } = 1;

    /// <summary>Cantidad máxima de elementos de la página.</summary>
    [Range(1, 100)]
    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; } = 25;

    /// <summary>Rechaza consultas cuyo contenido efectivo sea demasiado corto aunque incluyan espacios exteriores.</summary>
    /// <param name="validationContext">Contexto de DataAnnotations de la consulta.</param>
    /// <returns>Rechazo de consulta corta o secuencia vacía; no ejecuta búsqueda ni evalúa permisos.</returns>
    /// <remarks>Validate conserva el nombre exigido por IValidatableObject.</remarks>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Query is not null && Query.Trim().Length < 3)
            yield return new ValidationResult("STORAGE_PROCESSING_QUERY_INVALID", [nameof(Query)]);
    }
}

/// <summary>Fragmento autorizado con referencia versionada y archivo lógico seguro.</summary>
public sealed class StorageProcessingTextFragmentDto
{
    /// <summary>Referencia opaca de evidencia exacta.</summary>
    [JsonPropertyName("referenceKey")]
    public string ReferenceKey { get; init; } = string.Empty;

    /// <summary>Nombre lógico validado, sin directorio físico.</summary>
    [JsonPropertyName("logicalFileId")]
    public string LogicalFileId { get; init; } = string.Empty;

    /// <summary>Secuencia del fragmento dentro del archivo.</summary>
    [JsonPropertyName("sequence")]
    public int Sequence { get; init; }

    /// <summary>Página conocida; null cuando el formato no la provee.</summary>
    [JsonPropertyName("pageNumber")]
    public int? PageNumber { get; init; }

    /// <summary>Contenido del fragmento autorizado.</summary>
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;
}

/// <summary>Disponibilidad y página de texto vigente de un documento autorizado.</summary>
public sealed class StorageProcessingDocumentTextDto
{
    /// <summary>Diagnósticos de archivos autorizados y vigentes; no convierte una extracción fallida en ausencia de coincidencias.</summary>
    [JsonPropertyName("diagnostics")]
    public IReadOnlyList<StorageProcessingTextDiagnosticDto> Diagnostics { get; init; } = Array.Empty<StorageProcessingTextDiagnosticDto>();

    /// <summary>Gabinete canónico.</summary>
    [JsonPropertyName("gabinete")]
    public string Gabinete { get; init; } = string.Empty;

    /// <summary>Identificador público de documento.</summary>
    [JsonPropertyName("documentId")]
    public long DocumentId { get; init; }

    /// <summary>Disponibilidad real; no equivale al número de coincidencias.</summary>
    [JsonPropertyName("availability")]
    public string Availability { get; init; } = string.Empty;

    /// <summary>Versión del conjunto confirmado.</summary>
    [JsonPropertyName("contentVersion")]
    public string? ContentVersion { get; init; }

    /// <summary>Versión del perfil aplicado.</summary>
    [JsonPropertyName("profileVersion")]
    public string? ProfileVersion { get; init; }

    /// <summary>Versión del extractor aplicado.</summary>
    [JsonPropertyName("extractorVersion")]
    public string? ExtractorVersion { get; init; }

    /// <summary>Página pública contada desde uno.</summary>
    [Range(1, int.MaxValue)]
    [JsonPropertyName("page")]
    public int Page { get; init; } = 1;

    /// <summary>Cantidad máxima de elementos de la página.</summary>
    [Range(1, 100)]
    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; } = 25;

    /// <summary>Fragmentos seguros de la página cuando están disponibles.</summary>
    [JsonPropertyName("fragments")]
    public IReadOnlyList<StorageProcessingTextFragmentDto> Fragments { get; init; } = Array.Empty<StorageProcessingTextFragmentDto>();
}

/// <summary>Coincidencia autorizada y vigente, con extracto limitado.</summary>
public sealed class StorageProcessingSearchItemDto
{
    /// <summary>Gabinete acreditado.</summary>
    [JsonPropertyName("gabinete")]
    public string Gabinete { get; init; } = string.Empty;

    /// <summary>Identificador documental público.</summary>
    [JsonPropertyName("documentId")]
    public long DocumentId { get; init; }

    /// <summary>Disponibilidad de la extracción coincidente.</summary>
    [JsonPropertyName("availability")]
    public string Availability { get; init; } = string.Empty;

    /// <summary>Versión del conjunto confirmado.</summary>
    [JsonPropertyName("contentVersion")]
    public string ContentVersion { get; init; } = string.Empty;

    /// <summary>Versión del perfil aplicado.</summary>
    [JsonPropertyName("profileVersion")]
    public string ProfileVersion { get; init; } = string.Empty;

    /// <summary>Versión del extractor aplicado.</summary>
    [JsonPropertyName("extractorVersion")]
    public string ExtractorVersion { get; init; } = string.Empty;

    /// <summary>Referencia de fragmento de la extracción exacta.</summary>
    [JsonPropertyName("fragmentReference")]
    public string FragmentReference { get; init; } = string.Empty;

    /// <summary>Archivo lógico, sin ruta física.</summary>
    [JsonPropertyName("logicalFileId")]
    public string LogicalFileId { get; init; } = string.Empty;

    /// <summary>Página conocida si el formato la provee.</summary>
    [JsonPropertyName("pageNumber")]
    public int? PageNumber { get; init; }

    /// <summary>Extracto de hasta 320 caracteres, limitado por el servicio.</summary>
    [JsonPropertyName("snippet")]
    public string Snippet { get; init; } = string.Empty;
}

/// <summary>Total exacto y página calculados después de autorización y vigencia.</summary>
public sealed class StorageProcessingSearchPageDto
{
    /// <summary>Diagnósticos de archivos autorizados y vigentes; no convierte una extracción fallida en ausencia de coincidencias.</summary>
    [JsonPropertyName("diagnostics")]
    public IReadOnlyList<StorageProcessingTextDiagnosticDto> Diagnostics { get; init; } = Array.Empty<StorageProcessingTextDiagnosticDto>();

    /// <summary>Coincidencias autorizadas vigentes.</summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<StorageProcessingSearchItemDto> Items { get; init; } = Array.Empty<StorageProcessingSearchItemDto>();

    /// <summary>Página pública contada desde uno.</summary>
    [Range(1, int.MaxValue)]
    [JsonPropertyName("page")]
    public int Page { get; init; } = 1;

    /// <summary>Cantidad máxima de elementos de la página.</summary>
    [Range(1, 100)]
    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; } = 25;

    /// <summary>Total del conjunto autorizado antes de paginar.</summary>
    [JsonPropertyName("total")]
    public long Total { get; init; }
}

/// <summary>Diagnóstico controlado de disponibilidad textual sin mensajes crudos ni ubicaciones privadas.</summary>
public sealed class StorageProcessingTextDiagnosticDto
{
    /// <summary>Documento autorizado cuya versión fue comprobada.</summary>
    [JsonPropertyName("documentId")]
    public long DocumentId { get; init; }
    /// <summary>Archivo lógico afectado, sin ruta física.</summary>
    [JsonPropertyName("logicalFileId")]
    public string LogicalFileId { get; init; } = string.Empty;
    /// <summary>Código público controlado de disponibilidad.</summary>
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;
    /// <summary>Mensaje funcional seguro.</summary>
    [JsonPropertyName("userMessage")]
    public string UserMessage { get; init; } = string.Empty;
    /// <summary>Causa conocida del procesador; null cuando no está acreditada.</summary>
    [JsonPropertyName("technicalCode")]
    public string? TechnicalCode { get; init; }
    /// <summary>Detalle controlado de la causa, disponible también en Production.</summary>
    [JsonPropertyName("technicalDetail")]
    public string? TechnicalDetail { get; init; }
}
