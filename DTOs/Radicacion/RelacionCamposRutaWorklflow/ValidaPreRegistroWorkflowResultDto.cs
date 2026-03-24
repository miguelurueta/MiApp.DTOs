using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;

namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    /// <summary>
    /// Resultado de la prevalidacion workflow previa al registro de radicacion.
    /// </summary>
    public sealed class ValidaPreRegistroWorkflowResultDto
    {
        public string NombreRuta { get; set; } = string.Empty;
        public SolicitaEstructuraRutaWorkflowDto? RutaWorkflow { get; set; }
        public List<RelacionCamposRutaWorklflowDto> Relaciones { get; set; } = [];
    }
}
