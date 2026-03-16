namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    /// <summary>
    /// Resultado de la prevalidacion workflow previa al registro de radicacion.
    /// </summary>
    public sealed class ValidaPreRegistroWorkflowResultDto
    {
        public string NombreRuta { get; set; } = string.Empty;
        public List<RelacionCamposRutaWorklflowDto> Relaciones { get; set; } = [];
    }
}
