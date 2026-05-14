namespace MiApp.DTOs.DTOs.Workflow.Usuario
{
    public sealed class FirmaTemporalUsuarioWorkflowDto
    {
        public int IdUsuarioWorkflow { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public string RelativePath { get; init; } = string.Empty;
        public string UrlTemporal { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
    }
}
