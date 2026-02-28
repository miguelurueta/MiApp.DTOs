using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class RecuperarPasswordRequestDTO
    {
        public string User { get; set; } = string.Empty;
        public int IdModule { get; set; }
        public int IdEmpresa { get; set; }
        public string? Password { get; set; }   // opcional (nullable)
    }

}
