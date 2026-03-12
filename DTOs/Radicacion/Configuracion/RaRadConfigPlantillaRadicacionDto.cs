namespace MiApp.DTOs.DTOs.Radicacion.Configuracion
{
    /// <summary>
    /// DTO de salida para configuración de plantilla de radicación.
    /// </summary>
    public class RaRadConfigPlantillaRadicacionDto
    {
        public int id_rad_config_plantilla_radicacion { get; set; }
        public int system_plantilla_radicado_id_Plantilla { get; set; }
        public int Tipo_radicacion_plantilla { get; set; }
        public string? Descripcion_tipo_radicacion { get; set; }
        public int util_notificacion_remitente { get; set; }
        public int util_notificacion_destinatario { get; set; }
        public int util_valida_restriccion_radicacion { get; set; }
    }
}
