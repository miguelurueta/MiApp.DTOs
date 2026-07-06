namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    /// <summary>
    /// Contrato de salida para listado de radicados pendientes.
    /// </summary>
    public class ListaRadicadosPendientesDto
    {
        public long id_estado_radicado { get; set; }
        public string consecutivo_radicado { get; set; } = string.Empty;
        public string remitente { get; set; } = string.Empty;
        public string tramite { get; set; } = string.Empty;
        public string fecha_registro { get; set; } = string.Empty;
        public long id_tarea_workflow { get; set; }
        public object? opciones { get; set; }
    }
}
