using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class VerificarOtpRequest
    {
        public Guid ChallengeId { get; set; }
        public string Codigo { get; set; } = default!;
        public int IdModulo { get; set; }
    }
}
