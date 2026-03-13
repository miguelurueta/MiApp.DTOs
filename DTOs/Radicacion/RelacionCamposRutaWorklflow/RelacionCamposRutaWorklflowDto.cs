namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    /// <summary>
    /// DTO de salida para campos relacionados entre plantilla de radicacion y ruta.
    /// </summary>
    public sealed class RelacionCamposRutaWorklflowDto
    {
        public string NombreCampoPlantilla { get; set; } = string.Empty;
        public string TipoCampoPlantilla { get; set; } = string.Empty;
        public string DimensionCampoPlantilla { get; set; } = string.Empty;
        public string DatoCampoPlantilla { get; set; } = string.Empty;
        public string NombreCampoRuta { get; set; } = string.Empty;
        public string TipoCampoRuta { get; set; } = string.Empty;
        public string DimensionCampoRuta { get; set; } = string.Empty;
    }
}
