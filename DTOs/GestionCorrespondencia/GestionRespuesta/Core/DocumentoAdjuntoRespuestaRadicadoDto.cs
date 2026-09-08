namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core
{
    public sealed class DocumentoAdjuntoRespuestaRadicadoDto
    {
        public int IdAnexoRespuesta { get; set; }
        public int IdRespuestaRadicado { get; set; }
        public string Radicado { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string TipoAdjunto { get; set; } = string.Empty;
        public long IdImagen { get; set; }
        public string Gabinete { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
    }

    public sealed class DocumentoAdjuntoRespuestaRadicadoQueryDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string SortField { get; set; } = "idAnexoRespuesta";
        public string SortDir { get; set; } = "DESC";
        public bool IncludeTotal { get; set; } = true;
    }

    public sealed class DocumentoAdjuntoRespuestaRadicadoListDto
    {
        public long IdRespuestaRadicado { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public IReadOnlyList<DocumentoAdjuntoRespuestaRadicadoItemDto> Items { get; set; } = [];
    }

    public sealed class DocumentoAdjuntoRespuestaRadicadoItemDto
    {
        public long IdAnexoRespuesta { get; set; }
        public long IdRespuestaRadicado { get; set; }
        public long IdImagen { get; set; }
        public string Gabinete { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public string TipoAdjunto { get; set; } = "AnexoRespuesta";
        public string? Radicado { get; set; }
        public string? Asunto { get; set; }
        public bool PermiteVisualizar { get; set; }
        public bool PermiteEliminar { get; set; }
    }
}
