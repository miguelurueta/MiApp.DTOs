using System;

namespace MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion
{
    public class CAMPOS_PLANTILLA_VALIDACION_PQR
    {
        public int ID_CAMPO { get; set; }
        public string Nombre_Campo { get; set; }
        public string Tipo_Campo { get; set; }
        public int Unico_campo { get; set; }
        public int Aloja_null_campo { get; set; }
        public int Visible_Campo { get; set; }
        public int Obligatorio_Campo { get; set; }
        public int Campo_Iidenti_pqr { get; set; }
        public int Campo_anualidad_pqr { get; set; }
        public int Campo_nombre_pqr { get; set; }
        public string Aleas_Campo_pqr { get; set; }
        public int Campo_correo_electrnico_pqr { get; set; }
        public int Orden_Campos { get; set; }
        public int IDENTI_CAMPO { get; set; }
        public string TEXTO_CAMPO { get; set; }
        public string TEXTO_CAMPO_MODIFICADO { get; set; }
        public int valida_capital_text { get; set; }
        public int Campo_clasifcacion_identificacion_pqr { get; set; }
        public int Campo_clasificacion_identificacion { get; set; }
        public int Campo_clasificacion_poblacion_pqr { get; set; }
        public int Campo_clasificacion_poblacion { get; set; }
        public int Campo_clasificacion_sexo_pqr { get; set; }
        public int Campo_clasificacion_sexo { get; set; }
        public int tipo_iteractua_campo { get; set; }
        public int tipo_agrupacion_campo { get; set; }
    }
    // ----------------------------------------------------
    // CAMPOS PLANTILLA VALIDACION
    // ----------------------------------------------------
    public class CAMPOS_PLANTILLA_VALIDACION
    {
        public int ID_CAMPO { get; set; }
        public string Nombre_Campo { get; set; }
        public string Tipo_Campo { get; set; }
        public int Unico_campo { get; set; }
        public int Aloja_null_campo { get; set; }
        public int Visible_Campo { get; set; }
        public int Obligatorio_Campo { get; set; }
        public int Orden_Campos { get; set; }
        public int IDENTI_CAMPO { get; set; }
        public string TEXTO_CAMPO { get; set; }
        public string TEXTO_CAMPO_MODIFICADO { get; set; }
        public int valida_capital_text { get; set; }
        public int Campo_nombre_pqr { get; set; }
        public int Campo_correo_electrnico_pqr { get; set; }
        public string Aleas_Campo_pqr { get; set; }
    }

    // ----------------------------------------------------
    // VALIDACION PLANTILLA (SCRIPTS)
    // ----------------------------------------------------
    public class validacion_plantilla
    {
        public int ID_SCRIPT { get; set; }
        public string Campo_Plantilla { get; set; }
        public string TIPO_SCRIPT { get; set; }
        public string COMBINACION_TECLA { get; set; }
        public string VALOR_SCRIPT { get; set; }
        public int ESTADO_ESCRIPT { get; set; }
        public string PLATAFORMA_SCRIPT { get; set; }
        public int IDENTI_CAMPO { get; set; }
        public string TEXTO_CAMPO { get; set; }
        public string TEXTO_CAMPO_MODIFICADO { get; set; }
    }

    // ----------------------------------------------------
    // ASIGNACION PLANTILLA VALIDACION
    // ----------------------------------------------------
    public class asignacion_plantilla_validacion
    {
        public string Nombre_Campo_Fuente_Pla_Validacion { get; set; }
        public string Tipo_Campo_Fuente_Pla_Validacion { get; set; }
        public string Valor_Campo_Fuente_Pla_Validacion { get; set; }
        public string Nombre_Campo_Destino_Pla_Radicacion { get; set; }
        public string Tipo_Campo_Destino_Pla_Radciacion { get; set; }
        public string Valor_Campo_Destino_Pla_Radicacion { get; set; }
    }

    // ----------------------------------------------------
    // DATOS PLANTILLA VALIDACION
    // ----------------------------------------------------
    public class datos_plantilla_validacion
    {
        public int id_plantilla_validacion { get; set; }
        public string datos_campo_plantilla { get; set; }
    }

    public sealed class AsignacionCamposValidacionDinamicaRequestDto
    {
        public int IdScript { get; set; }
        public string CampoRadicacion { get; set; } = string.Empty;
        public int IdPlantillaRadicacion { get; set; }
        public string IdRegistroValidacion { get; set; } = string.Empty;
    }

    public sealed class AsignacionCamposValidacionDinamicaResponseDto
    {
        public int IdScript { get; set; }
        public string CampoRadicacion { get; set; } = string.Empty;
        public List<CampoAsignadoValidacionDinamicaDto> Campos { get; set; } = new();
    }

    public sealed class CampoAsignadoValidacionDinamicaDto
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string TipoCampo { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public bool SoloLectura { get; set; } = true;
        public string Origen { get; set; } = "VALIDACION_DINAMICA";
    }

    public sealed class TerceroFormularioRequestDto
    {
        public int IdScript { get; set; }
        public int? IdRegistro { get; set; }
        public string Modo { get; set; } = string.Empty;
    }

    public sealed class TerceroFormularioResponseDto
    {
        public int IdScript { get; set; }
        public int? IdRegistro { get; set; }
        public string NombrePlantillaValidacion { get; set; } = string.Empty;
        public string CampoPrimaryKey { get; set; } = string.Empty;
        public List<TerceroCampoFormularioDto> Campos { get; set; } = new();
        public TerceroPermisosDto Permisos { get; set; } = new();
        public TerceroUbicacionMetadataDto? Ubicacion { get; set; }
    }

    public sealed class TerceroCampoFormularioDto
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string AliasCampo { get; set; } = string.Empty;
        public string TipoCampo { get; set; } = string.Empty;
        public int? MaxLength { get; set; }
        public int Orden { get; set; }
        public bool Visible { get; set; }
        public bool Obligatorio { get; set; }
        public bool ValidaCapitalText { get; set; }
        public bool EsPrimaryKey { get; set; }
        public bool EsCampoNombre { get; set; }
        public bool EsCampoIdentificacion { get; set; }
        public string Control { get; set; } = "input";
        public bool? Autocomplete { get; set; }
        public object? Valor { get; set; }
    }

    public sealed class TerceroUbicacionMetadataDto
    {
        public bool Habilitada { get; set; }
        public List<string> CamposRequeridos { get; set; } = new();
        public List<TerceroCampoSeleccionDto> Campos { get; set; } = new();
    }

    public sealed class TerceroCampoSeleccionDto
    {
        public string NombreCampoLegacy { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public string Control { get; set; } = "select";
        public string? ValorActual { get; set; }
        public int? IdValorActual { get; set; }
        public List<TerceroCampoOpcionDto> Opciones { get; set; } = new();
        public TerceroCampoDependenciaDto? Dependencia { get; set; }
    }

    public sealed class TerceroCampoOpcionDto
    {
        public int Id { get; set; }
        public string Valor { get; set; } = string.Empty;
        public bool Seleccionado { get; set; }
    }

    public sealed class TerceroCampoDependenciaDto
    {
        public string CampoPadreCanonico { get; set; } = string.Empty;
        public string EndpointOpciones { get; set; } = string.Empty;
        public string ParametroPadre { get; set; } = string.Empty;
    }

    public class TerceroPermisosDto
    {
        public bool PuedeAdicionar { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeEliminar { get; set; }
    }

    [Obsolete("Usar TerceroPermisosDto para el contrato de permisos de terceros/remitentes.")]
    public sealed class TerceroFormularioPermisosDto : TerceroPermisosDto
    {
    }

    public sealed class TerceroGuardarRequestDto
    {
        public int IdScript { get; set; }
        public Dictionary<string, object?> Campos { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public bool ConfirmarHomonimia { get; set; }
        public string? CodigoConfirmacionHomonimia { get; set; }
        public TerceroHomonimiaConfirmacionDto? Homonimia { get; set; }
    }

    public sealed class TerceroActualizarRequestDto
    {
        public int IdScript { get; set; }
        public Dictionary<string, object?> Campos { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public bool ConfirmarHomonimia { get; set; }
        public string? CodigoConfirmacionHomonimia { get; set; }
        public TerceroHomonimiaConfirmacionDto? Homonimia { get; set; }
    }

    public sealed class TerceroEliminarRequestDto
    {
        public int IdScript { get; set; }
    }

    public sealed class TerceroCampoAutocompleteRequestDto
    {
        public int IdScript { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string TextoBuscado { get; set; } = string.Empty;
    }

    public sealed class TerceroCampoAutocompleteOptionDto
    {
        public object? IdValue { get; set; }
        public string TexValue { get; set; } = string.Empty;
    }

    public sealed class TerceroOperacionResponseDto
    {
        public int IdScript { get; set; }
        public int IdRegistro { get; set; }
        public TerceroRowTomDto RowTom { get; set; } = new();
        public TerceroDuplicidadResultadoDto? Duplicidad { get; set; }
        public TerceroDuplicidadResultadoDto? Homonimia { get; set; }
    }

    public sealed class TerceroRowTomDto
    {
        public object IdValue { get; set; } = string.Empty;
        public string TexValue { get; set; } = string.Empty;
    }

    public sealed class TerceroDuplicidadResultadoDto
    {
        public string CodigoRegla { get; set; } = string.Empty;
        public string NombreRegla { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public string Comparador { get; set; } = string.Empty;
        public List<TerceroDuplicidadCampoDto> Campos { get; set; } = new();
        public List<TerceroDuplicidadCandidatoDto> Candidatos { get; set; } = new();
    }

    public sealed class TerceroDuplicidadCampoDto
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string Normalizador { get; set; } = string.Empty;
        public string ValorNormalizado { get; set; } = string.Empty;
        public bool RequiereUnicoCampo { get; set; }
    }

    public sealed class TerceroDuplicidadCandidatoDto
    {
        public object? IdRegistro { get; set; }
        public string Texto { get; set; } = string.Empty;
        public Dictionary<string, object?> Valores { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class TerceroHomonimiaConfirmacionDto
    {
        public bool Confirmada { get; set; }
        public string? CodigoRegla { get; set; }
        public List<int> CandidatosRevisados { get; set; } = new();
    }
}
