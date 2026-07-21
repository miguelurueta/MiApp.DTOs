namespace MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion
{
    public sealed class TerceroScriptFormularioDataDto
    {
        public int IdScript { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string TipoScript { get; set; } = string.Empty;
        public int IdPlantillaValidacion { get; set; }
        public string NombrePlantillaValidacion { get; set; } = string.Empty;
        public int EstadoScript { get; set; }
        public int EstadoPlantilla { get; set; }
    }
}
