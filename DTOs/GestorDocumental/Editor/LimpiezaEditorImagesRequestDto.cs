namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class LimpiezaEditorImagesRequestDto
    {
        public bool DryRun { get; set; } = true;
        public int? OlderThanMinutes { get; set; }
        public int Limit { get; set; } = 0;
    }
}
