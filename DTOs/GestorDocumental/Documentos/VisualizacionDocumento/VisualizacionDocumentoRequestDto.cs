namespace MiApp.DTOs.DTOs.GestorDocumental.Documentos.VisualizacionDocumento
{
    public sealed class VisualizacionDocumentoRequestDto
    {
        public required string NombreGabinete { get; init; }
        public long IdDocumento { get; init; }
    }
}