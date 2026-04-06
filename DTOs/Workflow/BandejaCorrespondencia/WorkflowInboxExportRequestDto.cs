namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    /// <summary>
    /// Contrato publico del API para exportar la bandeja workflow.
    /// </summary>
    public sealed class WorkflowInboxExportRequestDto
    {
        public WorkflowColumnListMode ColumnMode { get; set; } = WorkflowColumnListMode.ListaGestionTramite;
        public string EstadoTramite { get; set; } = string.Empty;
        public int SearchType { get; set; } = 1;
        public string Search { get; set; } = string.Empty;
        public string SortField { get; set; } = string.Empty;
        public string SortDir { get; set; } = "ASC";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string Format { get; set; } = WorkflowInboxExportFormats.Csv;
        public string ExportMode { get; set; } = WorkflowInboxExportModes.AllMatching;
        public string ReportTitle { get; set; } = string.Empty;
        public List<WorkflowStructuredFilterDto> StructuredFilters { get; set; } = [];
    }
}
