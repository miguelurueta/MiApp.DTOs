namespace MiApp.DTOs.DTOs.Workflow.Flujo
{
    /// <summary>
    /// DTO de salida para la actividad de inicio de un flujo workflow.
    /// </summary>
    public sealed class SolicitaDatosActividadInicioFlujoDto
    {
        public int IdRegistroActividadFlujoTrabajo { get; set; }
        public int IdActividadFlujoTrabajo { get; set; }
        public int IdUsuarioWorkflowFlujoTrabajo { get; set; }
    }
}
