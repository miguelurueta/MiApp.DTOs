namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class ExpedienteStorageDto
    {
        public int? IdExpediente { get; init; }
        public int? IdTipoExpediente { get; init; }
        public int? IdTipoUnidadConservacion { get; init; }
        public int? IdUnidadConservacion { get; init; }
        public int? IdTipoUnidadDocumental { get; init; }
        public int? IdClaseDocumento { get; init; }
        public string? NombreExpediente { get; init; }
        public string? ClaseDocumento { get; init; }
        public string? NombreUnidadConservacion { get; init; }
    }
}
