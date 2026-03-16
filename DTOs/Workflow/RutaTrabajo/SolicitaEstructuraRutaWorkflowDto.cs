namespace MiApp.DTOs.DTOs.Workflow.RutaTrabajo
{
    /// <summary>
    /// DTO de salida para la consulta de rutas workflow activas.
    /// </summary>
    public sealed class SolicitaEstructuraRutaWorkflowDto
    {
        public int id_Ruta { get; set; }
        public string Nombre_Ruta { get; set; } = string.Empty;
        public string Descripcion_Ruta { get; set; } = string.Empty;
        public DateTime Fecha_Creacion { get; set; }
        public int Estado_Ruta { get; set; }
        public byte[] Archivo_Plantilla { get; set; } = [];
        public string Ruta_Archivo_Server { get; set; } = string.Empty;
        public string Archivo_Plantilla_Mindifucion { get; set; } = string.Empty;
    }
}
