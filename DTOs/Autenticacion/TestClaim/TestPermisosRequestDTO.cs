using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion.TestClaim
{
    public class TestPermisosRequestDTO
    {
        public int IdRemitDestInterno { get; set; }
        public int IdModulo { get; set; }
        public string DefaultDbAlias { get; set; } = "";
        
        // Seguridad
        public string ValidationToken { get; set; }="";

        // QA
        public bool StrictQa { get; set; } = false;

        // Exportación
        public bool ExportCsv { get; set; } = false;
    }

}
