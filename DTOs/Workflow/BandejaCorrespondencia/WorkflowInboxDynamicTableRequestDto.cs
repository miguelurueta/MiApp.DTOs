namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    /// <summary>
    /// Contrato interno enriquecido para construir la consulta dinamica de la bandeja workflow.
    /// </summary>
    public sealed class WorkflowInboxDynamicTableRequestDto
    {
        public string TableId { get; set; } = string.Empty;
        public int IdUsuarioGestion { get; set; }
        public int IdRutaWorkflow { get; set; }
        public string NombreRuta { get; set; } = string.Empty;
        public string DefaultDbAlias { get; set; } = string.Empty;
        public int IdActividad { get; set; }
        public int IdUsuarioWorkflow { get; set; }
        public WorkflowColumnListMode ColumnMode { get; set; } = WorkflowColumnListMode.ListaGestionTramite;
        public string EstadoTramite { get; set; } = string.Empty;
        public int TipoConsulta { get; set; } = 1;
        public string Search { get; set; } = string.Empty;
        public string SortField { get; set; } = string.Empty;
        public string SortDir { get; set; } = "ASC";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string ExportMode { get; set; } = WorkflowInboxExportModes.AllMatching;
        public List<WorkflowStructuredFilterDto> StructuredFilters { get; set; } = [];
    }
}
