namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public sealed class CampoRadicacionDto
    {
        public int IdDetallePlantillaRadicado { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
    }

    public sealed class RegistrarRadicacionEntranteRequestDto
    {
        public int IdPlantilla { get; set; }
        public string TipoRadicacion { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Remitente { get; set; } = string.Empty;
        public int? IdExpediente { get; set; }
        public bool EsRelacionado { get; set; }
        public List<int> RadicadosRelacionados { get; set; } = [];
        public List<CampoRadicacionDto> Campos { get; set; } = [];
    }

    public sealed class RegistrarRadicacionEntranteResponseDto
    {
        public string ConsecutivoRadicado { get; set; } = string.Empty;
        public string EstadoAsignacion { get; set; } = "Registrado";
        public List<string> Alertas { get; set; } = [];
        public Dictionary<string, object?> MetadataOperativa { get; set; } = [];
    }

    public sealed class ValidarRadicacionEntranteRequestDto
    {
        public int IdPlantilla { get; set; }
        public string TipoRadicacion { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Remitente { get; set; } = string.Empty;
    }

    public sealed class ValidarRadicacionEntranteResponseDto
    {
        public bool EsValido { get; set; }
        public List<string> Alertas { get; set; } = [];
    }

    public sealed class FlujoInicialDto
    {
        public int IdTipoTramite { get; set; }
        public string CodigoFlujo { get; set; } = string.Empty;
        public string ActividadInicial { get; set; } = string.Empty;
    }
}
