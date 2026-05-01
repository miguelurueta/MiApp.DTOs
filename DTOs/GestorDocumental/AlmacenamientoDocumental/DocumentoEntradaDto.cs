namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class DocumentoEntradaDto
    {
        public required string IdDocumento { get; init; }
        public required string ArchivoTemporalId { get; init; }
        public string? NombreOriginal { get; init; }
        public string? Extension { get; init; }
        public int NumeroPaginas { get; init; }
    }
}