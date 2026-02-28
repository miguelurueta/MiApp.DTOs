using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class LoginRequestDTO
    {
        public int IdEmpresa { get; set; }
        public int IdModulo { get; set; }
        public string User { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
