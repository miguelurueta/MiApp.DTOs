using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class RespuestaSegundoFactorDTO
    {
        public bool RequiereSegundoFactor { get; set; }
        public string ChallengeId { get; set; } = default!;
        public string Proveedor { get; set; } = default!; // EMAIL | TOTP
        public string? DestinoEnmascarado { get; set; }
    }
}
