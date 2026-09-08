namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    /// <summary>
    /// Resultado interno del servicio para que el controller retorne File(...).
    /// </summary>
    public sealed class RotuloRadicacionPdfResultDto
    {
        public byte[] PdfBytes { get; set; } = [];
        public string ContentType { get; set; } = "application/pdf";
        public string FileName { get; set; } = "rotulo-radicacion.pdf";
        public string ConsecutivoRadicado { get; set; } = string.Empty;
    }
}
