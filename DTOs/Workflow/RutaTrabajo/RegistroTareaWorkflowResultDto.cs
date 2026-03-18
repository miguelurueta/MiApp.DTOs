namespace MiApp.DTOs.DTOs.Workflow.RutaTrabajo
{
    /// <summary>
    /// DTO de salida para el registro atomico de una tarea workflow.
    /// </summary>
    public sealed class RegistroTareaWorkflowResultDto
    {
        /// <summary>
        /// Identificador autogenerado en INICIO_TAREAS_WORKFLOW.
        /// </summary>
        public long idTareaWorkflow { get; set; }
    }
}
