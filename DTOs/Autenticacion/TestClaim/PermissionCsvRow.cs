using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion.TestClaim
{
    public class PermissionCsvRow
    {
        public string Modulo { get; set; }
        public string Claim { get; set; }
        public string Table { get; set; }
        public string Field { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // OK | REMOVED | METADATA_MISSING
    }

}
