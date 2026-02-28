using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion.TestClaim
{
    public sealed class PermissionMetadata
    {
        public string Claim { get; init; } = default!;
        public string Modulo { get; init; } = default!;
        public string Table { get; init; } = default!;
        public string Field { get; init; } = default!;
        public string Description { get; init; } = default!;
    }

}
