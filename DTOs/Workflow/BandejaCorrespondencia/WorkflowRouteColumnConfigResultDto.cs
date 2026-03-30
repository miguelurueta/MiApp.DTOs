using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    public sealed class WorkflowRouteColumnConfigResultDto
    {
        public int IdRutaWorkflow { get; set; }
        public string Mode { get; set; } = string.Empty;
        public List<WorkflowDynamicColumnDefinitionDto> Columns { get; set; } = [];
    }
}
