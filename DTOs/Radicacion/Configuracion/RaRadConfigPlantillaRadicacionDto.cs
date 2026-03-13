namespace MiApp.DTOs.DTOs.Radicacion.Configuracion
{
    /// <summary>
    /// DTO de salida para configuración de plantilla de radicación.
    /// </summary>
    public class RaRadConfigPlantillaRadicacionDto
    {
        public int id_config_plantilla_radicacion { get; set; }
        public int system_plantilla_radicado_id_Plantilla { get; set; }
        public int Tipo_radicacion_plantilla { get; set; }
        public string? Descripcion_tipo_radicacion { get; set; }
        public int? requiere_respuesta { get; set; }
        public int? util_tipo_modulo_envio { get; set; }
        public int? estado { get; set; }
    }
}
