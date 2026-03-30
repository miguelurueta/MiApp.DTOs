namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    public sealed class WorkflowRouteColumnConfigRequestDto
    {
        public int IdRutaWorkflow { get; set; }
        public string DefaultDbAlias { get; set; } = string.Empty;
        public WorkflowColumnListMode Mode { get; set; } = WorkflowColumnListMode.ListaTarea;
    }
}
