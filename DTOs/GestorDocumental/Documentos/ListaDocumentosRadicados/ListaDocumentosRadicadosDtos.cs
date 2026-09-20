using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;

namespace MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados
{
    public sealed class ListaDocumentosRadicadosTreeQueryRequestDto
    {
        public int ColumnMode { get; set; } = 2;
        public string EstadoTramite { get; set; } = string.Empty;
        public int SearchType { get; set; } = 1;
        public string Search { get; set; } = string.Empty;
        public string SortField { get; set; } = "ID";
        public string SortDir { get; set; } = "ASC";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public List<WorkflowStructuredFilterDto> StructuredFilters { get; set; } = [];
        public bool IncludeConfig { get; set; } = true;
        public bool? EnablePagination { get; set; }
        public bool? EnableColumnFilters { get; set; }
        public string ViewMode { get; set; } = "flatDocuments";
        public string? ParentRowId { get; set; }
        public string? ParentNodeType { get; set; }
        public int Level { get; set; } = 1;

        public string TableId { get; set; } = "InboxListaDocumentosRadicado";
        /// <summary>Compatibilidad de entrada: el backend lo resuelve nuevamente desde Radicado.</summary>
        public string? NombreGabinete { get; set; }
        /// <summary>Compatibilidad de entrada: el backend aplica siempre la relación canónica ENLASE.</summary>
        public string? CampoRadicado { get; set; }
        public string Radicado { get; set; } = string.Empty;
        /// <summary>Selecciona de forma explícita el resolver: RADICACION o WORKFLOW.</summary>
        public string ResolutionSource { get; set; } = string.Empty;
        /// <summary>Tipo de radicado para RADICACION: entrante o saliente.</summary>
        public string? Tipo { get; set; }
        /// <summary>Identificador de ruta requerido exclusivamente para WORKFLOW.</summary>
        public int? IdRutaWorkflow { get; set; }
        /// <summary>Identificador de tarea requerido exclusivamente para WORKFLOW.</summary>
        public int? IdTareaWorkflow { get; set; }
        /// <summary>
        /// Política de acceso para WORKFLOW: GESTION_RESPUESTA o WORKFLOW_INBOX.
        /// Si se omite en WORKFLOW, el backend aplica GESTION_RESPUESTA.
        /// No aplica para RADICACION.
        /// </summary>
        public string? WorkflowAccessMode { get; set; }
        public string DocumentRelationScope { get; set; } = "documentsOnly";
        /// <summary>
        /// Contexto de origen enviado por la pantalla para habilitar el contrato de eliminación.
        /// El backend lo normaliza; no constituye una autorización de borrado.
        /// </summary>
        public string SourceModule { get; set; } = string.Empty;
        public int AplicaTrd { get; set; } = 0;
    }

    public sealed class ListaDocumentosRadicadosTreeActionRequestDto
    {
        public string TableId { get; set; } = "InboxListaDocumentosRadicado";
        public string ViewMode { get; set; } = "flatDocuments";
        public string ActionId { get; set; } = string.Empty;
        public string RowId { get; set; } = string.Empty;
        public string? ParentRowId { get; set; }
        public string NodeType { get; set; } = "documento";
        public Dictionary<string, object?>? Payload { get; set; }
    }

    public sealed class ListaDocumentosRadicadosTreeMutationResultDto
    {
        public string Operation { get; set; } = string.Empty;
        public string AffectedRowId { get; set; } = string.Empty;
        public string? ParentRowId { get; set; }
        public bool RequiresReloadNode { get; set; }
        public object? Row { get; set; }
        public ListaDocumentosRadicadosResolveRequestDto? DocumentResolveRequest { get; set; }
    }

    public sealed class ListaDocumentosRadicadosResolveRequestDto
    {
        public string NombreGabinete { get; set; } = string.Empty;
        public long IdDocumento { get; set; }
    }

    public sealed class ListaDocumentosRadicadosLegacyRowDto
    {
        public long ID { get; set; }
        public int DBT { get; set; }
        public int PAG { get; set; }
        public string TIPODOCUMENTO { get; set; } = string.Empty;
        public string ESTADO_FIRMA_DIGITAL { get; set; } = string.Empty;
        public string? ENLASE { get; set; }
    }

    public sealed class ListaDocumentosRadicadosQueryResultDto
    {
        public IReadOnlyList<ListaDocumentosRadicadosLegacyRowDto> Rows { get; init; } = [];
        public int TotalRecords { get; init; }
    }
}



