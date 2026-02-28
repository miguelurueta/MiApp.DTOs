using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion.TestClaim
{
    public class PermissionQaResult
    {
        /// <summary>
        /// Módulo afectado (GD, WF, WFD, RA)
        /// </summary>
        public string Modulo { get; set; } = string.Empty;

        /// <summary>
        /// Tipo de error QA:
        /// - METADATA_MISSING
        /// - PERMISSION_REMOVED
        /// </summary>
        public string ErrorType { get; set; } = string.Empty;

        /// <summary>
        /// Lista de claims involucrados
        /// </summary>
        public List<string> Claims { get; set; } = new();
    }
}
