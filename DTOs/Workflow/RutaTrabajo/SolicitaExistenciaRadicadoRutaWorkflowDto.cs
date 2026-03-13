namespace MiApp.DTOs.DTOs.Workflow.RutaTrabajo
{
    /// <summary>
    /// DTO de salida para consulta de existencia de radicado en ruta workflow.
    /// </summary>
    public sealed class SolicitaExistenciaRadicadoRutaWorkflowDto
    {
        public string Radicado { get; set; } = string.Empty;
        public long IdTareaWorkflow { get; set; }
        public string EstadoExistenciaRadicado { get; set; } = "NO";
    }
}
