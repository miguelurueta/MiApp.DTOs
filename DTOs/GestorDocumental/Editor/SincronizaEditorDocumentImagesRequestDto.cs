using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.Editor
{
    public sealed class SincronizaEditorDocumentImagesRequestDto
    {
        public long DocumentId { get; set; }
        public List<string> ImageUids { get; set; } = new();
    }
}
