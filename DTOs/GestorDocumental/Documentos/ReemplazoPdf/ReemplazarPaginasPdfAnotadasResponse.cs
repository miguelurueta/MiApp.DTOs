namespace MiApp.DTOs.DTOs.GestorDocumental.Documentos.ReemplazoPdf
{
    public sealed class ReemplazarPaginasPdfAnotadasResponse
    {
        public long IdDocumento { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public IReadOnlyList<int> PaginasReemplazadas { get; init; } = Array.Empty<int>();
        public string RutaArchivoFinal { get; init; } = string.Empty;
        public string RutaRespaldo { get; init; } = string.Empty;
        public long TamanoAnteriorBytes { get; init; }
        public long TamanoNuevoBytes { get; init; }
        public string HashAnteriorSha256 { get; init; } = string.Empty;
        public string HashNuevoSha256 { get; init; } = string.Empty;
        public string RequestId { get; init; } = string.Empty;
    }
}
