

namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public class CDeRelacionEstadoRetriccionDto
    {
        public int IdRestriTipoDestInterno { get; set; }
        public int IdTipoRestriccion { get; set; }
        public string DescripcionTipo { get; set; } = string.Empty;
        public int MoluloRadicacion { get; set; }
        public int ModuloRadicacionSimple { get; set; }
        public int ModuloRadicacionInterna { get; set; }
    }
    public class parameterRestricionDestinatario {
        public string ValueAuto { get; set; }= string.Empty;
        public required CDeRelacionEstadoRetriccionDto CDeRelacionEstadoRetriccionDto { get; set; }
    }
}

