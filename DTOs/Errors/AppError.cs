using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Errors
{
    public class AppError
    {
        public string Type { get; set; } = default!; // Validation | Business | Technical
        public string? Code { get; set; }
        public string Message { get; set; } = default!;
        public string? UserMessage { get; set; }
        public string? Field { get; set; } // solo para Validation
    }

}
