using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Selecciona la política base o un gabinete del ámbito autenticado.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class StorageProcessingPolicyQueryDto
{
    /// <summary>Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada.</summary>
    [StringLength(80)]
    [RegularExpression(StorageProcessingDtoRules.PatronGabinete)]
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }
}

/// <summary>Solicita una política sin permitir que el cliente cambie base, actor o pausa.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdateStorageProcessingPolicyRequestDto : IValidatableObject
{
    /// <summary>Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada.</summary>
    [StringLength(80)]
    [RegularExpression(StorageProcessingDtoRules.PatronGabinete)]
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }

    /// <summary>Modo base enabled/disabled, o override inherit/enabled/disabled.</summary>
    [Required]
    [RegularExpression(@"\A(enabled|disabled|inherit)\z")]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }

    /// <summary>Perfil configurado; su existencia y compatibilidad se comprueban en servidor.</summary>
    [StringLength(80)]
    [RegularExpression(@"\A\S(?:.{0,78}\S)?\z")]
    [JsonPropertyName("profileKey")]
    public string? ProfileKey { get; init; }

    /// <summary>Límite positivo de bytes, sujeto a los límites efectivos del perfil.</summary>
    [Range(typeof(ulong), "1", "18446744073709551615")]
    [JsonPropertyName("maxBytes")]
    public ulong? MaxBytes { get; init; }

    /// <summary>Límite positivo de páginas, sujeto al perfil efectivo.</summary>
    [Range(1, int.MaxValue)]
    [JsonPropertyName("maxPages")]
    public int? MaxPages { get; init; }

    /// <summary>Revisión observada; cero permite crear una política todavía ausente.</summary>
    [Required]
    [Range(typeof(long), "0", "9223372036854775807")]
    [JsonPropertyName("expectedRevision")]
    public long? ExpectedRevision { get; init; }

    /// <summary>Impide solicitar herencia para la política base, que no tiene un nivel superior.</summary>
    /// <param name="validationContext">Contexto de DataAnnotations de esta petición.</param>
    /// <returns>Rechazo de modo base inválido o secuencia vacía cuando la combinación es válida.</returns>
    /// <remarks>Validate conserva el nombre exigido por IValidatableObject; no comprueba permisos ni consulta datos.</remarks>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Mode == "inherit" && string.IsNullOrWhiteSpace(Gabinete))
            yield return new ValidationResult("STORAGE_PROCESSING_BASE_POLICY_INVALID", [nameof(Mode)]);
    }
}

/// <summary>Solicita cambiar la pausa operativa conservando la política de habilitación.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdateStorageProcessingPauseRequestDto
{
    /// <summary>Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada.</summary>
    [StringLength(80)]
    [RegularExpression(StorageProcessingDtoRules.PatronGabinete)]
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }

    /// <summary>Pausa explícita; false también debe enviarse como valor presente.</summary>
    [Required]
    [JsonPropertyName("paused")]
    public bool? Paused { get; init; }

    /// <summary>Revisión observada; cero permite crear una política todavía ausente.</summary>
    [Required]
    [Range(typeof(long), "0", "9223372036854775807")]
    [JsonPropertyName("expectedRevision")]
    public long? ExpectedRevision { get; init; }
}

/// <summary>Política y revisiones públicas sin identificadores técnicos de base ni snapshot interno.</summary>
public sealed class StorageProcessingPolicyDto
{
    /// <summary>Gabinete canónico o null para política base.</summary>
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }

    /// <summary>Modo configurado en el nivel consultado.</summary>
    [JsonPropertyName("mode")]
    public string Mode { get; init; } = string.Empty;

    /// <summary>Habilitación efectiva de procesamiento.</summary>
    [JsonPropertyName("effectiveEnabled")]
    public bool EffectiveEnabled { get; init; }

    /// <summary>Pausa operativa efectiva.</summary>
    [JsonPropertyName("effectivePaused")]
    public bool EffectivePaused { get; init; }

    /// <summary>Perfil efectivo cuando existe.</summary>
    [JsonPropertyName("profileKey")]
    public string? ProfileKey { get; init; }

    /// <summary>Revisión del nivel consultado.</summary>
    [JsonPropertyName("revision")]
    public long Revision { get; init; }

    /// <summary>Revisión de política base considerada.</summary>
    [JsonPropertyName("baseRevision")]
    public long BaseRevision { get; init; }

    /// <summary>Revisión de override considerada.</summary>
    [JsonPropertyName("cabinetRevision")]
    public long CabinetRevision { get; init; }

    /// <summary>Límite efectivo de bytes.</summary>
    [JsonPropertyName("maxBytes")]
    public ulong? MaxBytes { get; init; }

    /// <summary>Límite efectivo de páginas.</summary>
    [JsonPropertyName("maxPages")]
    public int? MaxPages { get; init; }
}

/// <summary>Resultado de pausa independiente de la disponibilidad del perfil o motor.</summary>
public sealed class StorageProcessingPauseDto
{
    /// <summary>Gabinete canónico o null para el nivel base.</summary>
    [JsonPropertyName("gabinete")]
    public string? Gabinete { get; init; }
    /// <summary>Pausa configurada en el nivel modificado.</summary>
    [JsonPropertyName("paused")]
    public bool Paused { get; init; }
    /// <summary>Pausa efectiva, incluida la pausa base.</summary>
    [JsonPropertyName("effectivePaused")]
    public bool EffectivePaused { get; init; }
    /// <summary>Revisión confirmada con la auditoría.</summary>
    [JsonPropertyName("revision")]
    public long Revision { get; init; }
}
