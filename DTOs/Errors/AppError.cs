using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.DTOs.DTOs.Errors
{
    public class AppError
    {
        public string Type { get; set; } = default!; // Validation | Business | Technical
        public string Message { get; set; } = default!;
        public string? Field { get; set; } // solo para Validation
    }

}
