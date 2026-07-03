namespace MiApp.DTOs.DTOs.GestorDocumental.ConfiguracionUpload
{
    public sealed class ConfiguracionUploadResponseDto
    {
        public int? IdConfigUploadGestion { get; set; }
        public string? ExtensionUpload { get; set; }
        public long? LengUpload { get; set; }
        public string? NameProceso { get; set; }
        public int? EstadoProceso { get; set; }
    }
}
