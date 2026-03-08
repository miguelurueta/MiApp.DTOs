using MiApp.DTOs.DTOs.GestorDocumental.Sede;
using MiApp.DTOs.DTOs.GestorDocumental.usuario;

namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public class ParametrosRadicadosDto
    {
        public NombreAreaRemitdestDto NombreAreaRemitdest { get; set; } = new();
        public TipoDocEntranteParametroDto TipoDocEntrante { get; set; } = new();
        public IdSedeNombreDto IdSedeNombre { get; set; } = new();
        public RemitDestInternoParametroDto RemitDestInterno { get; set; } = new();
    }
}
