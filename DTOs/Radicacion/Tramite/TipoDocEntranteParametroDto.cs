using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public class TipoDocEntranteParametroDto
    {
        public int IdTipoDocEntrante { get; set; }
        public string DescripcionDoc { get; set; } = string.Empty;
        public int SystemPlantillaRadicadoIdPlantilla { get; set; }
        public int? NumeroDiasVence { get; set; }
        public int EstadoTipoDocumento { get; set; }
        public int FlowTipo { get; set; }
        public int RequiereRespuesta { get; set; }
        public int CodigoGabineteWorkflow { get; set; }
        public string NombreGabineteWorkflow { get; set; } = string.Empty;
        public int TipoTramite { get; set; }
        public int? IdWfFlujoTrabajo { get; set; }
        public int UtilRadicacionSimple { get; set; }
        public int UtilEnvioCorreoCertificado { get; set; }
        public int UtilFirmaDigitalProtocoloRespuesta { get; set; }
        public int UtilAgregaDigitalProtocoloRespuesta { get; set; }
        public Dictionary<string, object?> ExtraParametros { get; set; } = new();
    }
}
