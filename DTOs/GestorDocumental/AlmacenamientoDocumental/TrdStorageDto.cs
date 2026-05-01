namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class TrdStorageDto
    {
        public int? IdArea { get; init; }
        public int? IdSerie { get; init; }
        public int? IdSubSerie { get; init; }
        public int? IdTipoDocumento { get; init; }
        public string? NombreArea { get; init; }
        public string? NombreSerie { get; init; }
        public string? NombreSubSerie { get; init; }
        public string? NombreTipoDocumento { get; init; }
    }
}