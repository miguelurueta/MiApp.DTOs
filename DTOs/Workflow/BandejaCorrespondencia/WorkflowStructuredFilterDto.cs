namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    /// <summary>
    /// Filtro estructurado opcional para la bandeja workflow.
    /// </summary>
    public sealed class WorkflowStructuredFilterDto
    {
        public string Field { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty;
        public object? Value { get; set; }
        public object? ValueFrom { get; set; }
        public object? ValueTo { get; set; }
    }
}
