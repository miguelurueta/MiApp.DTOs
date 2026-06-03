namespace MiApp.DTOs.DTOs.GestorDocumental.Documentos.ReemplazoPdf
{
    public sealed class ReemplazarPaginasPdfAnotadasRequest
    {
        public required string NombreGabinete { get; init; }
        public long IdDocumento { get; init; }
        public string? RutaTemporalId { get; init; }
        public string? OriginalPdfPassword { get; init; }
        public string? SourceDocumentHashSha256 { get; init; }
        public string? SourceDocumentVersion { get; init; }
        public required IReadOnlyList<PaginaPdfAnotadaTemporalDto> Paginas { get; init; }
        public string? Motivo { get; init; }
        public string? DescOp { get; init; }
        public string? ModuloRegistro { get; init; }
        public string? Radicado { get; init; }
        public long? IdTareaWorkflow { get; init; }
        public long? IdRutaWorkflow { get; init; }
        public string? TipologiaDocumental { get; init; }
    }

    public sealed class PaginaPdfAnotadaTemporalDto
    {
        public int PageNumber { get; init; }
        public string? RutaTemporalId { get; init; }
        public required string ArchivoTemporalId { get; init; }
        public string? ContentType { get; init; }
        public string? HashSha256Esperado { get; init; }
        public double? SourcePageWidth { get; init; }
        public double? SourcePageHeight { get; init; }
        public int? SourcePageRotation { get; init; }
        public string? SourcePageFingerprintSha256 { get; init; }
    }
}
