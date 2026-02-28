using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Home.Menu
{
    public class RaMenuPrincipalDto
    {
        public int IdMenuPrincipal { get; set; }
        public string NombreModulo { get; set; } = string.Empty;
        public string ValueNode { get; set; } = string.Empty;
        public string ToltipNode { get; set; } = string.Empty;
        public string UrlNode { get; set; } = string.Empty;
        public string PageName { get; set; } = string.Empty;
        public int VisibleNode { get; set; }
        public string NodoPlantillaRadicado { get; set; } = string.Empty;
        public string TipoPlantilla { get; set; } = string.Empty;
        public int IdPlantilla { get; set; }
        public string UrlExterna { get; set; } = string.Empty;
        public string UrlContent { get; set; } = string.Empty;
        public string ValueContent { get; set; } = string.Empty;
        public string ValueCard { get; set; } = string.Empty;
        public string ValueCardConten { get; set; } = string.Empty;
        public string TIpoModulo { get; set; } = string.Empty;
        public int AcesoDirecto { get; set; }
        public int? IdPadre { get; set; }
        public int Orden { get; set; }
        public string Icono { get; set; } = string.Empty;
    }

}
