using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.GestorDocumental.usuario
{
    /// <summary>
    /// Gaurda la caracterización del usuario de
    /// gestión para el despliegue
    /// </summary>
    public class UsuarioCaracterizacionDto
    {
        public int IdRemitente { get; set; }
        public required string NombreRemitente { get; set; }
        public required string CargoRemite { get; set; }
        public required string CorreoElectronico { get; set; }
        public required string TelefonoUsuario { get; set; }
        public required string Identificacion { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public required string NombreArea { get; set; }
        public required string DescripcionArea { get; set; }
    }

}
