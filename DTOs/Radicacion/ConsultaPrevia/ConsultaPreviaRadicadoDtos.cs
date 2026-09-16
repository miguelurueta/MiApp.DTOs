using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia
{
    public sealed class ConsultaPreviaRadicadoEstructuraDto
    {
        public long IdPlantilla { get; set; }
        public string NombrePlantilla { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoCampoDto> Campos { get; set; } = [];
        public ConsultaPreviaRadicadoLimitsDto Limits { get; set; } = new();
    }

    public sealed class ConsultaPreviaRadicadoCampoDto
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public string TipoDato { get; set; } = "text";
        public string Control { get; set; } = "text";
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ConsultaPreviaRadicadoAutocompleteConfigDto? Autocomplete { get; set; }
        public string Operador { get; set; } = "contains";
        public int Orden { get; set; }
        public bool Visible { get; set; }
        public bool Requerido { get; set; }
        public bool PermiteRango { get; set; }
        public bool EsFijo { get; set; }
        public string Origen { get; set; } = "plantilla";
        public int? LongitudMaxima { get; set; }
        [JsonIgnore]
        public int? CampoSistema { get; set; }
        [JsonIgnore]
        public string ComportamientoCampo { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoSelectOptionDto> Opciones { get; set; } = [];
    }

    public sealed class ConsultaPreviaRadicadoSelectOptionDto
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoLimitsDto
    {
        public int MaxCampos { get; set; }
        public bool Truncated { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteRequestDto
    {
        public string Tipo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public int? Limite { get; set; }
        public IReadOnlyDictionary<string, object?> Contexto { get; set; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteResponseDto
    {
        public string NombreCanonico { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoAutocompleteItemDto> Items { get; set; } = [];
        public bool HasMore { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteItemDto
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteConfigDto
    {
        public bool Enabled { get; set; }
        public int MinSearchLength { get; set; }
        public int MaxResults { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoQueryRequestDto
    {
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoFiltroDto> Filtros { get; set; } = [];
        public string? Search { get; set; }
        public int? SearchType { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string? SortField { get; set; }
        public string? SortDir { get; set; }
        public ConsultaPreviaRadicadoSortDto? Sort { get; set; }
        public bool? IncludeConfig { get; set; }
        public ConsultaPreviaRadicadoQueryLimitsDto Limits { get; set; } = new();
    }

    public sealed class ConsultaPreviaRadicadoFiltroDto
    {
        public string NombreCanonico { get; set; } = string.Empty;
        public string? NombreCampo { get; set; }
        public string Operador { get; set; } = "contains";
        public object? Valor { get; set; }
        public string? ValorDesde { get; set; }
        public string? ValorHasta { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoSortDto
    {
        public string NombreCanonico { get; set; } = string.Empty;
        public string Direction { get; set; } = "asc";
    }

    public sealed class ConsultaPreviaRadicadoQueryLimitsDto
    {
        public int MaxPageSize { get; set; } = 100;
        public int DefaultPageSize { get; set; } = 25;
    }

    public sealed class ConsultaPreviaRadicadoDetalleDto
    {
        public string Radicado { get; set; } = string.Empty;
        public long? IdRadicado { get; set; }
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string NombrePlantilla { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoDetalleCampoDto> Campos { get; set; } = [];
        public ConsultaPreviaRadicadoAccionesDto AccionesDisponibles { get; set; } = new();
        public string RequestId { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoDetalleCampoDto
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public object? Valor { get; set; }
        public string TipoDato { get; set; } = "text";
        public int Orden { get; set; }
        public bool Destacado { get; set; }
        public bool Visible { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAccionesDto
    {
        public bool PuedeVerDocumentos { get; set; }
        public bool PuedeCopiarDatos { get; set; }
        public bool PuedeAnexarExpediente { get; set; }
        public bool PuedeRelacionar { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoCopiarDatosRequestDto
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public long IdPlantillaOrigen { get; set; }
        public long IdPlantillaDestino { get; set; }
        public string TipoDestino { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public Dictionary<string, object?>? CamposDestinoActuales { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoCopiarDatosResponseDto
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public long IdPlantillaOrigen { get; set; }
        public long IdPlantillaDestino { get; set; }
        public string TipoDestino { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoCampoCopiableDto> Campos { get; set; } = [];
        public IReadOnlyList<ConsultaPreviaRadicadoCampoNoMapeadoDto> CamposNoMapeados { get; set; } = [];
        public bool RequiereConfirmacionSobrescritura { get; set; }
        public string RequestId { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoCampoCopiableDto
    {
        public string NombreCampoOrigen { get; set; } = string.Empty;
        public string NombreCampoDestino { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public object? Valor { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ConsultaPreviaRadicadoReferenciaCampoCopiableDto? Referencia { get; set; }
        public string Estrategia { get; set; } = "copiar";
        public bool SobrescribeValorExistente { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoReferenciaCampoCopiableDto
    {
        public string Rol { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int Id { get; set; }
        public string NombreCampoIdDestino { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoCampoNoMapeadoDto
    {
        public string NombreCampoOrigen { get; set; } = string.Empty;
        public string? NombreCanonico { get; set; }
        public string Etiqueta { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoAnexarExpedienteRequestDto
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public string? RadicadoDestino { get; set; }
        public long? IdRadicacionTemporal { get; set; }
        public string? ExpedienteOrigen { get; set; }
        public string Modo { get; set; } = string.Empty;
        public bool? Confirmar { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAnexarExpedienteResponseDto
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public string? RadicadoDestino { get; set; }
        public long? IdRadicacionTemporal { get; set; }
        public string ExpedienteRelacionado { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public bool Aplicado { get; set; }
        public bool RequiereConfirmacion { get; set; }
        public int TotalExpedientesRelacionados { get; set; }
        public string RequestId { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoRelacionRequestDto
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public string? RadicadoDestino { get; set; }
        public long? IdRadicacionTemporal { get; set; }
        public string Modo { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public bool? Confirmar { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoRelacionResponseDto
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public string? RadicadoDestino { get; set; }
        public long? IdRadicacionTemporal { get; set; }
        public string Modo { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public int TotalRelaciones { get; set; }
        public bool Aplicado { get; set; }
        public bool DuplicadoEvitado { get; set; }
        public string RequestId { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoRelacionOperacionDto
    {
        public string Operacion { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public bool RequiereConfirmacion { get; set; }
        public bool SoportaRadicadoDestino { get; set; }
        public bool SoportaRadicacionTemporal { get; set; }
    }
}
