namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class AlmacenarDocumentoResponse
    {
        public AlmacenarDocumentoInfo Documento { get; init; } = new();
        public AlmacenarDocumentoAnexoRespuestaInfo? AnexoRespuesta { get; init; }
        public AlmacenarDocumentoIndiceInfo? Indice { get; init; }
        public AlmacenarDocumentoWorkflowInfo? Workflow { get; init; }
    }

    public sealed class AlmacenarDocumentoInfo
    {
        public long IdAlmacen { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public string NombreArchivoFinal { get; init; } = string.Empty;
    }

    public sealed class AlmacenarDocumentoAnexoRespuestaInfo
    {
        public long? IdAnexoRespuesta { get; init; }
        public long IdRespuestaRadicado { get; init; }
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string NombreArchivo { get; init; } = string.Empty;
        public bool Created { get; init; }
    }

    public sealed class AlmacenarDocumentoIndiceInfo
    {
        public string ProviderKey { get; init; } = string.Empty;
        public bool Resolved { get; init; }
        public string? SourceTrace { get; init; }
    }

    public sealed class AlmacenarDocumentoWorkflowInfo
    {
        public bool LogInserted { get; init; }
        public long? IdTareaWorkflow { get; init; }
        public int? IdRutaWorkflow { get; init; }
    }
}
