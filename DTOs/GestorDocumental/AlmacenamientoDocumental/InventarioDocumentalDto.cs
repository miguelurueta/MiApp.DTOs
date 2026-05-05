namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class InventarioDocumentalDto
    {
        public int IdUsuarioGestion { get; init; }
        public int IdEmpresa { get; init; }
        public string? Radicado { get; init; }
        public string? FechaElaboracion { get; init; }
        public string? SegundoNombreDocumento { get; init; }
    }
}
