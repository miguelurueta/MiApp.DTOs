namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class LimpiezaEditorImagesResponseDto
    {
        public int TotalOrphansDetected { get; set; }
        public int TotalMarkedAsDeleted { get; set; }
        public List<long> ImageIds { get; set; } = new();
        public bool DryRun { get; set; }
        public int OlderThanMinutes { get; set; }
        public int Limit { get; set; }
    }
}
