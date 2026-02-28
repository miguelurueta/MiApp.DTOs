using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.GestorDocumental.usuario
{
    public class RemitenteConArea
    {
        public int IdRemitente { get; set; }
        public required string NombreRemitente { get; set; }
        public required string CargoRemite { get; set; }
        public required string CorreoElectronico { get; set; }
        public required string TelefonoUsuario { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string NombreArea { get; set; } = string.Empty;
        public string DescripcionArea { get; set; } = string.Empty;
    }

}
