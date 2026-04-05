namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    /// <summary>
    /// Resultado backend de la exportacion workflow listo para responder como archivo.
    /// </summary>
    public sealed class WorkflowInboxExportFileDto
    {
        public string Format { get; set; } = WorkflowInboxExportFormats.Csv;
        public string ContentType { get; set; } = "text/csv";
        public string FileName { get; set; } = string.Empty;
        public byte[] FileBytes { get; set; } = [];
        public int TotalRecords { get; set; }
    }
}
