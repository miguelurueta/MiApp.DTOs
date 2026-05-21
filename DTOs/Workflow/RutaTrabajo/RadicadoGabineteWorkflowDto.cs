namespace MiApp.DTOs.DTOs.Workflow.RutaTrabajo
{
    /// <summary>
    /// DTO de salida para resolver el gabinete de un documento workflow por radicado o por id de tarea.
    /// </summary>
    public sealed class RadicadoGabineteWorkflowDto
    {
        public string Radicado { get; set; } = string.Empty;
        public long IdTareaWorkflow { get; set; }
        public long IdGabinete { get; set; }
        public string NombreGabinete { get; set; } = string.Empty;
        public string EstadoExistenciaRadicado { get; set; } = "NO";
    }
}

