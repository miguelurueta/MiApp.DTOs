namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    /// <summary>
    /// Contrato de salida para la fecha limite de respuesta de un tramite.
    /// </summary>
    public class FechaLimiteRespuestaDto
    {
        public int IdTipoTramite { get; set; }
        public int IdPlantilla { get; set; }
        public int DiasVencimiento { get; set; }
        public string FechaLimiteRespuesta { get; set; } = string.Empty;
    }
}
