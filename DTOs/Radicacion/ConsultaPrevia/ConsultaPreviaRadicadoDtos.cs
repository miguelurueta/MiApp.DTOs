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
        public string Operador { get; set; } = "contains";
        public int Orden { get; set; }
        public bool Visible { get; set; }
        public bool Requerido { get; set; }
        public bool PermiteRango { get; set; }
        public bool EsFijo { get; set; }
        public string Origen { get; set; } = "plantilla";
        public int? LongitudMaxima { get; set; }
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
}
