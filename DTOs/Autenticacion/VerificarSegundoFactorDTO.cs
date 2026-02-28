using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class VerificarSegundoFactorDTO
    {
        public string ChallengeId { get; set; } = default!;
        public string Code { get; set; } = default!;
    }
}
