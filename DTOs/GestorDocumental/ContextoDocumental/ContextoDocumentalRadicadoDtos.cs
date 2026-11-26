using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental
{
    public sealed class ContextoDocumentalRadicadoQueryDto
    {
        [JsonPropertyName("sourceModule")]
        public string? SourceModule { get; init; }

        [JsonPropertyName("resolutionSource")]
        public string? ResolutionSource { get; init; }

        [JsonPropertyName("tipo")]
        public string? Tipo { get; init; }

        [JsonPropertyName("idRutaWorkflow")]
        public int? IdRutaWorkflow { get; init; }

        [JsonPropertyName("idTareaWorkflow")]
        public int? IdTareaWorkflow { get; init; }
    }

    public sealed class ContextoDocumentalRadicadoDto
    {
        [JsonPropertyName("radicado")]
        public string Radicado { get; init; } = string.Empty;

        [JsonPropertyName("tipo")]
        public string? Tipo { get; init; }

        [JsonPropertyName("nombreGabinete")]
        public string NombreGabinete { get; init; } = string.Empty;

        [JsonPropertyName("sourceModule")]
        public string SourceModule { get; init; } = string.Empty;

        [JsonPropertyName("codigoImpl")]
        public string CodigoImpl { get; init; } = string.Empty;

        [JsonPropertyName("nombreModulo")]
        public string? NombreModulo { get; init; }

        [JsonPropertyName("campoRadicado")]
        public string? CampoRadicado { get; init; }

        [JsonPropertyName("documentRelationScope")]
        public string? DocumentRelationScope { get; init; }

        [JsonPropertyName("idTareaWorkflow")]
        public int? IdTareaWorkflow { get; init; }

        /// <summary>Documento persistido cuando el origen utiliza referencias propias.</summary>
        [JsonPropertyName("idDocumento"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public long? IdDocumento { get; init; }
        /// <summary>Expediente informado por el contexto de Producción.</summary>
        [JsonPropertyName("idExpediente"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? IdExpediente { get; init; }
        /// <summary>Registro de Producción con precisión decimal conservada.</summary>
        [JsonPropertyName("idRegistroProduccionDocumental"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? IdRegistroProduccionDocumental { get; init; }
        /// <summary>Registro de Migración con precisión decimal conservada.</summary>
        [JsonPropertyName("idRegistroMigracion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? IdRegistroMigracion { get; init; }
        /// <summary>Columnas de gabinete verificadas, exclusivas del alcance interno de lectura.</summary>
        [JsonIgnore]
        public string[]? CamposGabinete { get; init; }

        [JsonPropertyName("businessKey")]
        public string? BusinessKey { get; init; }
    }
}
