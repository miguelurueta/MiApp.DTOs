using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion.TestClaim
{
    public class TestUserClaimResponseDTO
    {
        public List<ClaimDTO> ClaimsEmitidos { get; set; }

        public List<PermissionDebugDTO> CatalogoAplicado { get; set; }

        public List<PermissionQaResult> QaWarnings { get; set; }   // permisos retirados
        public List<PermissionQaResult> QaErrors { get; set; }     // metadata faltante

        public bool QaPassed => !QaErrors.Any();

       
    }

}
