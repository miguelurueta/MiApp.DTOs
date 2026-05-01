namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class CampoIndexacionDto
    {
        public required string NombreCampo { get; init; }
        public string? Valor { get; init; }
        public bool EsObligatorio { get; init; }
    }
}