namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class AlmacenarDocumentoResponse
    {
        public long IdAlmacen { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public string NombreArchivoFinal { get; init; } = string.Empty;
        public string RequestId { get; init; } = string.Empty;
    }
}