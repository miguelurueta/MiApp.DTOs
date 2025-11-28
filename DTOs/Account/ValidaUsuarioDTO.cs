using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.DTOs.DTOs.Account
{
    public class ValidaUsuarioDTO
    {
        public int IdEmpresa { get; set; }
        public int IdModulo { get; set; }

        public string? User { get; set; }
        public string? Pasword { get; set; }

        public string? DefaultDbAlias { get; set; }  // Opcional

        // Resultado de validación (se llenará en Services)
        public string? TipoModulo { get; set; }
        public int? UsuarioWorkflow { get; set; }
        public int? UsuarioDocuarchi { get; set; }
        public object? DataModulo { get; set; }
        public object? Empresa { get; set; }
        public object? RestUserGestion { get; set; }
        public object? UsuarioGestion { get; set; }
    }

}
