using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class OptRecoveryPaswResponseDTO
    {
        public string token { get; set; } = default!;
        public DateTime expiracion { get; set; }
        public int idModule { set; get; }
        public UsuarioAutenticadoDTO usuario { get; set; } = default!;
    }
}
