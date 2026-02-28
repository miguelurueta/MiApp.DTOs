using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class RefreshTokenResultDTO
    {
        public UsuarioAutenticadoDTO Usuario { get; set; } = default!;
        public string NuevoRefreshToken { get; set; } = "";
        public DateTime NuevaExpiracion { get; set; }
    }
}
