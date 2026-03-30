namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    public sealed class ConfiguracionListadoRutaDto
    {
        public int IdConfiguracion { get; set; }
        public int RutasWorkflowIdRuta { get; set; }
        public int IdCampo { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string TipoCampo { get; set; } = string.Empty;
        public bool ListaTarea { get; set; }
        public int OrdenaTarea { get; set; }
        public int Prioridad { get; set; }
        public bool CampoRadicado { get; set; }
        public bool CampoTramite { get; set; }
        public bool CampoFechaVence { get; set; }
        public bool CampoBeneficiario { get; set; }
        public bool ListaGestionTamite { get; set; }
        public int OrdenListaGestionTamite { get; set; }
        public bool CampoCodigoBarras { get; set; }
    }
}
