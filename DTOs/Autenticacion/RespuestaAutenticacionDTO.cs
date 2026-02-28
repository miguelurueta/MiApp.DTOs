using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class RespuestaAutenticacionDTO
    {
        public string token { get; set; } = default!;
        public DateTime expiracion { get; set; }
        public UsuarioAutenticadoDTO usuario { get; set; } = default!;
    }
}
