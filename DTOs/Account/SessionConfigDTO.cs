using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.DTOs.DTOs.Account
{
    public class SessionConfigDTO
    {
        public int IdleTimeout { get; set; }
        public int IdleTimeoutMinutes { get; set; }
    }
}
