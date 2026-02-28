using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion.TestClaim
{
    public class TestPermisosResponseDTO
    {
        public List<ClaimDTO>? Claims { get; set; }
        public List<string>? Permissionss { get; set; }
        public List<PermissionDebugDTO> Permissions { get; set; } = new();
    }

    public class ClaimDTO
    {
        public string? Type { get; set; }
        public string? Value { get; set; }
    }
}
