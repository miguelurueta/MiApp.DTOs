using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Autenticacion
{
    public class RecuperarPasswordResponseDTO
    {
        public string challengeId { set; get; } = "";
        public string destinoEnmascarado { set; get; } = "";
        public int tiempoExpira { set; get; }
        public int userId { set; get; }
        public int idModule { set; get; }
    }
}
