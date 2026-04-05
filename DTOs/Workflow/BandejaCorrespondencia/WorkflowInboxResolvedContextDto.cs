namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    /// <summary>
    /// Contexto workflow resuelto en backend para la bandeja dinamica.
    /// </summary>
    public sealed class WorkflowInboxResolvedContextDto
    {
        public int IdUsuarioWorkflow { get; set; }
        public int IdGrupoWorkflow { get; set; }
        public int IdRutaWorkflow { get; set; }
        public string NombreRuta { get; set; } = string.Empty;
        public int IdActividad { get; set; }
        public int? NumeroTareaLista { get; set; }
    }
}
