namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    /// <summary>
    /// Modos soportados para construir el listado de columnas dinamicas del workflow.
    /// </summary>
    public enum WorkflowColumnListMode
    {
        ListaTarea = 1,
        ListaGestionTramite = 2
    }

    /// <summary>
    /// Solicitud de metadata de columnas configuradas para una ruta workflow.
    /// </summary>
    public sealed class WorkflowRouteColumnConfigRequestDto
    {
        /// <summary>
        /// Identificador de la ruta workflow cuya configuracion sera consultada.
        /// </summary>
        public int IdRutaWorkflow { get; set; }

        /// <summary>
        /// Alias de base de datos por defecto usado por las capas posteriores.
        /// </summary>
        public string DefaultDbAlias { get; set; } = string.Empty;

        /// <summary>
        /// Modo de listado requerido para resolver las columnas dinamicas.
        /// </summary>
        public WorkflowColumnListMode Mode { get; set; } = WorkflowColumnListMode.ListaTarea;
    }

    /// <summary>
    /// Fila cruda de configuracion_listado_ruta usada para mapear metadata de columnas workflow.
    /// </summary>
    public sealed class ConfiguracionListadoRutaDto
    {
        public int IdConfiguracion { get; set; }
        public int RutasWorkflowIdRuta { get; set; }
        public int IdCampo { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string TipoCampo { get; set; } = string.Empty;
        public bool ListaTarea { get; set; }
        public int OrdenaTarea { get; set; }
        public int Prioridad { get; set; }
        public bool CampoRadicado { get; set; }
        public bool CampoTramite { get; set; }
        public bool CampoFechaVence { get; set; }
        public bool CampoBeneficiario { get; set; }
        public bool ListaGestionTamite { get; set; }
        public int OrdenListaGestionTamite { get; set; }
        public bool CampoCodigoBarras { get; set; }
    }

    /// <summary>
    /// Definicion de columna dinamica resuelta para la bandeja workflow.
    /// </summary>
    public sealed class WorkflowDynamicColumnDefinitionDto
    {
        /// <summary>
        /// Clave estable usada por consumidores UI y procesos de ordenamiento.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Nombre visible de la columna.
        /// </summary>
        public string ColumnName { get; set; } = string.Empty;

        /// <summary>
        /// Nombre tecnico de la columna SQL resuelta para consultas dinamicas posteriores.
        /// </summary>
        public string SqlColumnName { get; set; } = string.Empty;

        public string DataType { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsVisible { get; set; } = true;
        public bool IsSortable { get; set; } = true;
        public bool IsFilterable { get; set; } = true;
        public bool IsRadicadoField { get; set; }
        public bool IsTramiteField { get; set; }
        public bool IsFechaVenceField { get; set; }
        public bool IsBeneficiarioField { get; set; }
        public bool IsCodigoBarrasField { get; set; }
    }

    /// <summary>
    /// Resultado de metadata de columnas resueltas para una ruta workflow.
    /// </summary>
    public sealed class WorkflowRouteColumnConfigResultDto
    {
        public int IdRutaWorkflow { get; set; }
        public string Mode { get; set; } = string.Empty;
        public List<WorkflowDynamicColumnDefinitionDto> Columns { get; set; } = [];
    }

    /// <summary>
    /// Filtro estructurado reutilizable para consultas dinamicas de la bandeja workflow.
    /// </summary>
    public sealed class WorkflowStructuredFilterDto
    {
        /// <summary>
        /// Campo al que aplica el filtro.
        /// </summary>
        public string Field { get; set; } = string.Empty;

        /// <summary>
        /// Operador logico del filtro estructurado.
        /// </summary>
        public string Operator { get; set; } = string.Empty;

        public object? Value { get; set; }
        public object? ValueFrom { get; set; }
        public object? ValueTo { get; set; }
    }

    /// <summary>
    /// Solicitud principal para construir una bandeja workflow dinamica.
    /// </summary>
    public sealed class WorkflowInboxDynamicTableRequestDto
    {
        public string TableId { get; set; } = string.Empty;
        public string DefaultDbAlias { get; set; } = string.Empty;
        public int IdUsuarioWorkflow { get; set; }
        public int IdRutaWorkflow { get; set; }
        public int IdActividad { get; set; }
        public string NombreRuta { get; set; } = string.Empty;
        public string EstadoTramite { get; set; } = string.Empty;
        public int TipoConsulta { get; set; }
        public string Search { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string SortField { get; set; } = string.Empty;
        public string SortDir { get; set; } = "asc";
        public WorkflowColumnListMode ColumnMode { get; set; } = WorkflowColumnListMode.ListaTarea;
        public List<WorkflowStructuredFilterDto> StructuredFilters { get; set; } = [];
    }
}
