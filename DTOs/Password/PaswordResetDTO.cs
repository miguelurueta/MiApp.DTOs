using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MiApp.DTOs.DTOs.Password
{
    public class PaswordResetDTO
    {
        public string newPassword { set; get; }="";
        public string confirmNewPassword { set; get; }="";
        public string token { set; get; }="";
        public int userId { set; get; }
        public int idModule { set; get; }
    }
}
