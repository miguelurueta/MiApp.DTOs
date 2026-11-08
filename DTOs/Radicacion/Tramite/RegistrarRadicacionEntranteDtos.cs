using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public sealed class CampoRadicacionDto
    {
        public int IdDetallePlantillaRadicado { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
    }

    public sealed class RemitenteRadicacionDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int id_Dest_Ext { get; set; }
    }

    public sealed class TipoTramiteRadicacionDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int tipo_doc_entrante { get; set; }
    }

    public sealed class DestinatarioRadicacionDto
    {
        public string Destinatario { get; set; } = string.Empty;
        public int id_Remit_Dest_Int { get; set; }
    }

    public sealed class FlujoTrabajoRadicacionDto
    {
        public string NombreFlujo { get; set; } = string.Empty;
        public int id_tipo_flujo_workflow { get; set; }
    }

    public sealed class TipoRadicadoEntradaDto
    {
        public string TipoRadicacion { get; set; } = string.Empty;
        public int IdTipoRadicado { get; set; }
    }

    public sealed class TipoPlantillaRadicadoDto
    {
        public string TipoPlantillaRadicado { get; set; } = string.Empty;
        public int IdTipoPlantillaRdicado { get; set; }
    }

    public sealed class ExpedienteRelacionadoDto
    {
        public string Expediente { get; set; } = string.Empty;
        public int idExpediente { get; set; }
    }

    public sealed class RadicadoRelacionadoDto
    {
        public string consecutivoRelacionadohijo { get; set; } = string.Empty;
        public int idregistroradicadohijo { get; set; }
        public int idplantillahijo { get; set; }
    }

    public sealed class RegistrarRadicacionEntranteRequestDto
    {
        [JsonIgnore]
        public int IdPlantilla { get; set; }
        public int tipoModuloRadicacion { get; set; } = 1;
        public string ASUNTO { get; set; } = string.Empty;
        public RemitenteRadicacionDto Remitente { get; set; } = new();
        public DestinatarioRadicacionDto Destinatario { get; set; } = new();
        public TipoTramiteRadicacionDto Tipo_tramite { get; set; } = new();
        public FlujoTrabajoRadicacionDto RE_flujo_trabajo { get; set; } = new();
        public TipoRadicadoEntradaDto TipoRadicado { get; set; } = new();
        public TipoPlantillaRadicadoDto TipoPlantillaRadicado { get; set; } = new();
        public ExpedienteRelacionadoDto expedienteRelacionado { get; set; } = new();
        public List<RadicadoRelacionadoDto> radicadoRelacionados { get; set; } = [];
        public string ANEXOS_COR { get; set; } = string.Empty;
        public string FECHALIMITERESPUESTA { get; set; } = string.Empty;
        public int? numeroFolios { get; set; }
        public List<CampoRadicacionDto> Campos { get; set; } = [];
    }

    public sealed class RegistrarRadicacionEntranteResponseDto
    {
        public string ConsecutivoRadicado { get; set; } = string.Empty;
        public ReturnRegistraRadicacionDto ReturnRegistraRadicacion { get; set; } = new();
        public string EstadoAsignacion { get; set; } = "Registrado";
        public List<string> Alertas { get; set; } = [];
        public Dictionary<string, object?> MetadataOperativa { get; set; } = [];
        /// <summary>Contexto acreditado del documento registrado; no representa la clasificación ni una tipología seleccionada.</summary>
        public RadicacionPendienteContextoDocumentalDto? ContextoDocumental { get; set; }
        public int? PlantillaId { get; set; }
        public int? TipoPlantillaId { get; set; }
        public int? EstadoActual { get; set; }
        public long? IdTareaWorkflow { get; set; }
        public int? IdRutaWorkflow { get; set; }
        public bool RequiereGestionDocumental { get; set; }
        public bool TieneTramiteDocumentalActivoEstado0 { get; set; }
        public string DestinoPostRegistro { get; set; } = "resumen";
    }

    public sealed class ReturnRegistraRadicacionDto
    {
        public string ConsecutivoRadicado { get; set; } = string.Empty;
        public int IdRadicado { get; set; }
        public int IdEstadoRadicado { get; set; }
    }

    public sealed class ValidarRadicacionEntranteRequestDto
    {
        public int IdPlantilla { get; set; }
        public string TipoRadicacion { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public RemitenteRadicacionDto Remitente { get; set; } = new();
    }

    public sealed class ValidarRadicacionEntranteResponseDto
    {
        public bool EsValido { get; set; }
        public List<string> Alertas { get; set; } = [];
    }

    public sealed class FlujoInicialDto
    {
        public int IdTipoTramite { get; set; }
        public string CodigoFlujo { get; set; } = string.Empty;
        public string ActividadInicial { get; set; } = string.Empty;
    }
}
