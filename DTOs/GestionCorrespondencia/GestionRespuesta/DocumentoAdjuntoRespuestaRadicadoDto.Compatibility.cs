using System;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta
{
    [Obsolete("Use MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.DocumentoAdjuntoRespuestaRadicadoDto.")]
    public sealed class DocumentoAdjuntoRespuestaRadicadoDto
    {
        public int IdAnexoRespuesta { get; set; }
        public int IdRespuestaRadicado { get; set; }
        public string Radicado { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string TipoAdjunto { get; set; } = string.Empty;
        public long IdImagen { get; set; }
        public string Gabinete { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
    }
}
