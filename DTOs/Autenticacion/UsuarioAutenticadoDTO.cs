using MiApp.DTOs.DTOs.Account;
using MiApp.DTOs.DTOs.Autenticacion.TestClaim;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class UsuarioAutenticadoDTO
    {
        public int usuarioId { get; set; }
        public string login { get; set; } = default!;
        public string? email { get; set; }
        public string nombre { get; set; } = default!;
        public bool activo { get; set; }
        public string? defaulalias { get; set;}
        public string? defaulaliaswf { get; set; }
        public DateTime? fechaLimiteAcceso { get; set; }
        public List<ClaimDTOs> claims { get; set; } = new();
        public List<string> permisos { get; set; } = new();

    }
    public class ClaimDTOs
    {
        public string nombre { get; set; } = default!; // permission, role, scope
        public string valor { get; set; } = default!;  // GD.EXPEDIENTE_VER
    }

}
