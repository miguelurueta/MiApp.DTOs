namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public class ParametrosBackendRadicacionDto
    {
        public int IdAreaRemitDestInterno { get; set; }
        public string NombreAreaRemitDestInterno { get; set; } = string.Empty;
        public int IdTipoDocEntrante { get; set; }
        public string DescripcionTipoDocEntrante { get; set; } = string.Empty;
        public int IdSede { get; set; }
        public string NombreSede { get; set; } = string.Empty;
    }
}
