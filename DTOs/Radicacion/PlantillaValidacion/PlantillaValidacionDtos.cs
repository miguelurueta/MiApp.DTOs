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
}

