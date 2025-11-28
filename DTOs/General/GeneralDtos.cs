using System;
using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.General
{
    // ------------------------------
    // AUTOCOMPLETE
    // ------------------------------
    public class AutoCompleteRequest
    {
        public string NameDbsAuto { get; set; }
        public string NameTableAuto { get; set; }
        public string NameCampoAuto { get; set; }
        public string Value { get; set; }
        public string FechaConsulta { get; set; }
        public object IdTable { get; set; }
    }

    public class AutoResult
    {
        public string Result { get; set; }
        public List<string> Country { get; set; } = new List<string>();
    }

    // ------------------------------
    // AWSOME BUTTON ATTRIBUTES
    // ------------------------------
    public class Class_config_general_service_boton_atributes_awsome
    {
        public string Element_i_name_atribute_color_awsome { get; set; }
        public string Element_i_name_atribute_fas_awsome { get; set; }
        public string Element_i_name_atribute_boton_awsome { get; set; }
        public string Element_i_name_atribute_dimension_awsome { get; set; }
        public string Element_a_name_atribute_color_awsome { get; set; }
        public string Element_a_name_atribute_fas_awsome { get; set; }
        public string Element_a_name_atribute_boton_awsome { get; set; }
        public string Element_a_name_atribute_dimension_awsome { get; set; }
        public string Element_a_name_atribute_onclclick_awsome { get; set; }
        public string Element_a_name_atribute_title_awsome { get; set; }
        public string Element_a_name_atribute_tip_event_awsome { get; set; }
        public List<Class_config_general_atributes_awsome> Element_a_atribute_atributes_boton_awsome { get; set; }
        public List<Class_config_general_atributes_awsome> Element_a_atribute_atributes_row_awsome { get; set; }
    }

    public class Class_config_general_atributes_awsome
    {
        public string name_atribute { get; set; }
        public string value_atribute { get; set; }
    }

    // ------------------------------
    // TOM SELECT
    // ------------------------------
    public class class_config_gneral_service_row_option_tom_select
    {
        public int id_value { get; set; }
        public string tex_value { get; set; }
        public string text_value_descritipo { get; set; }
    }

    public class class_config_gneral_service_row_tom
    {
        public List<class_config_gneral_service_row_option_tom_select> row_tom { get; set; }
        public string error_gestion { get; set; }
    }

    // ------------------------------
    // SIMPLE RESPONSE OBJECTS
    // ------------------------------
    public class class_service_operatio_control
    {
        public string dms_id_registro { get; set; }
        public string error_gestion { get; set; }
    }

    public class class_config_general_parmeter_interface_show
    {
        public long id_registro { get; set; }
        public string class_service { get; set; }
        public string name_service { get; set; }
        public string name_container { get; set; }
        public string name_control_padre { get; set; }
        public string name_space_campo { get; set; }
        public int asigna_valor { get; set; }
        public string apost_name_content { get; set; }
        public int add_check { get; set; }
        public string name_table { get; set; }
        public int id_script { get; set; }
        public string name_control_tittle { get; set; }
        public string value_control_tittle { get; set; }
    }

    // ------------------------------
    // SUPER DTO PRINCIPAL
    // ------------------------------
    public class Class_config_general_service
    {
        public string Tupcae_label { get; set; }
        public string label_input_class_font { get; set; }
        public string Place_Holder { get; set; }
        public string control_input_class { get; set; }
        public string name_campo { get; set; }
        public string atrib_campo_n { get; set; }
        public string aleas_campo { get; set; }
        public string tipo_control { get; set; }
        public string value_campo { get; set; }
        public string value_campo_old { get; set; }
        public string texto_campo { get; set; }
        public string value_campo_beetwen { get; set; }
        public string texto_campo_beetwen { get; set; }
        public int campo_beetwen { get; set; }
        public int max_leng_campo { get; set; }
        public int obligatorio_campo { get; set; }
        public int disable_campo { get; set; }
        public string name_space_campo { get; set; }
        public int alow_null { get; set; }
        public int alow_tipo_value { get; set; }
        public int campo_tip { get; set; }
        public int control_tip_correo { get; set; }
        public string tipo_campo { get; set; }
        public string error_gestion { get; set; }
        public string dbms_control { get; set; }
        public string tbl_control { get; set; }
        public int dms_id_registro { get; set; }
        public string name_campo_id { get; set; }
        public string clas_service_control { get; set; }
        public string service_control { get; set; }
        public string result_service_control { get; set; }
        public int atrib_chek { get; set; }
        public int campo_unico { get; set; }
        public int valida_capital_text { get; set; }
        public string name_clase_general { get; set; }
        public string name_tab_control { get; set; }
        public List<Class_config_general_event_element> event_control { get; set; }
        public string onChangeAction { get; set; }
        public List<Class_service_ilist_drowlist> ilist_row_drowlist { get; set; }
        public List<Class_config_general_service_drowlist> config_service_drowlis { get; set; }
        public List<Class_config_general_service_drowlist> config_service_drowlis_destino { get; set; }
        public List<Class_config_general_service_boton_atributes_awsome> config_service_boton_atributes_awsome { get; set; }
        public List<class_service_control_error> config_service_controls_error { get; set; }
        public string drow_name_controls_destino { get; set; }
        public string drow_name_padre_control { get; set; }
        public string drow_name_control_id { get; set; }
        public string title_control { get; set; }
        public string type_cells_alow_control { get; set; }
        public string tooltipAyuda { get; set; }
        public int Tipo_script { get; set; }
        public int id_escript { get; set; }
        public string name_plantilla_validacion { get; set; }
        public int id_plantilla { get; set; }
        public string campo_nombre_plantilla_val { get; set; }
        public string campo_primary_plantilla_val { get; set; }
        public string url_class_service_control_plantilla { get; set; }
        public string service_control_plantilla { get; set; }
        public string Tom_alow { get; set; }
        public string Tom_option { get; set; }
        public string Tom_item { get; set; }
        public List<class_config_gneral_service_row_tom> Item_Tom_Select { get; set; }
        public List<class_config_gneral_service_row_option_tom_select> Item_Tom_row { get; set; }
        public ParameterTomSelelect TomPParameterTomSelelect { get; set; }
        public string serviceName { get; set; }
        public string apiMethod { get; set; }
        public string case_Option { get; set; }
        public string case_Item { get; set; }
        public string placeholder { get; set; }
        public List<CDCamposUpdateIndiceBach> CamposUpdateIndiceBach { get; set; }
        public string TagSesion { get; set; }
        public string ComportamientoCampo { get; set; }
        public string dataClear { get; set; }

        // ---- Clases internas ----

        public class CDCamposUpdateIndiceBach
        {
            public string NombreCampo { get; set; }
            public string TipoCampo { get; set; }
            public string ValorCampo { get; set; }
        }

        public class CDTomParameter
        {
            public string NombreCampo { get; set; }
            public string ValorCampo { get; set; }
        }

        public class class_service_control_error
        {
            public string id_name_campo { get; set; }
            public string name_espace { get; set; }
        }

        public class Class_config_general_event_element
        {
            public string name_event_control { get; set; }
            public object name_function_event_control { get; set; }
        }

        public class Class_config_general_service_delete
        {
            public string name_campo_condicion { get; set; }
            public string value_campo_condicion { get; set; }
        }

        public class Class_config_general_service_auto_complete
        {
            public string name_dbs_auto { get; set; }
            public string name_table_auto { get; set; }
            public string name_campo_auto { get; set; }
            public string value_auto { get; set; }
            public string clas_service_control_auto { get; set; }
            public string service_control_auto { get; set; }
            public string control_destino { get; set; }
            public string name_plantilla_validacion { get; set; }
            public string campo_nombre_plantilla_val { get; set; }
            public string campo_primary_plantilla_val { get; set; }
            public List<CDTomParameter> TomParameter { get; set; } = new List<CDTomParameter>();
        }
    }

    // ------------------------------
    // ROW DROP LIST DTO
    // ------------------------------
    public class Class_service_ilist_drowlist
    {
        public string id_value { get; set; }
        public string value_campo { get; set; }
    }

    // ------------------------------
    // DROWLIST CONFIG DTO
    // ------------------------------
    public class Class_config_general_service_drowlist
    {
        public string defaultAlias { get; set; }
        public string name_dbs_auto { get; set; }
        public string name_table_auto { get; set; }
        public string name_campo_value { get; set; }
        public string name_campo_condicion { get; set; }
        public string name_campo_orden { get; set; }
        public string tipo_orden { get; set; }
        public string value_condicion { get; set; }
        public string value_default { get; set; }
        public int limit_rows { get; set; }
        public string name_campo_primary { get; set; }
        public int addd_seleccion { get; set; }
        public string value_seleccion { get; set; }
        public int campo_estado_auto_lista { get; set; }
    }

    // ----------------------------------------------------------------------
    // ParameterTomSelelect (si ya existe en tu proyecto, elimino esta)
    // ----------------------------------------------------------------------
    public class ParameterTomSelelect
    {
        public string defaultDbAlias { get; set; }
        public string NombrePlantillaValidacion { get; set; }
        public string NombreCampo { get; set; }
        public string NameCampoPrimary { get; set; }
        public string ValueAuto { get; set; }
        public int id_escript { get; set; }

        public List<CamposTomSelect> CamposTomSelect { get; set; }
        public List<CamposTomList> CamposTomList { get; set; }

        public string onItemAddAction { get; set; }
        public string onItemRemoveAction { get; set; }

        public int IdTipoRestriccion { get; set; }
        public int IdRestriccion { get; set; }
    }
    //public class ParameterTomSelelect
    //{
    //    public List<CamposTomList> CamposTomList { get; set; }
    //    public List<CamposTomSelect> CamposTomSelect { get; set; }
    //    public string NameCampoPrimary { get; set; }
    //    public string ValueAuto { get; set; }
    //    public string NombrePlantillaValidacion { get; set; }
    //}
    public class CamposTomSelect
    {
        public string NombreCampoTomSlect { get; set; }
    }
    public class CamposTomList
    {
        public string NameCampo { get; set; }
        public String NombreCampoTomList { get; set; }  
    }
    #region TomSelect

    

    

    #endregion

    #region Validación Plantilla → Radicación

    /// <summary>
    /// Representa la estructura con los datos de asignación
    /// desde la plantilla de validación hasta la interfaz de radicación
    /// </summary>
    public class EstructuraValidacionPlantillaRadicado
    {
        public string NombreCampoFuentePlaValidacion { get; set; }
        public string TipoCampoFuentePlaValidacion { get; set; }
        public string ValorCampoFuentePlaValidacion { get; set; }

        public string NombreCampoDestinoPlaRadicacion { get; set; }
        public string TipoCampoDestinoPlaRadciacion { get; set; }
        public string ValorCampoDestinoPlaRadicacion { get; set; }
    }

    #endregion

    #region AutoComplete

    public class ParameterAutoComplete
    {
        public string TextoBuscado { get; set; }
        public string defaultDbAlias { get; set; }
        public string tbl_control { get; set; }
        public string name_campo { get; set; }

        public Dictionary<string, object> extraParams { get; set; }
            = new Dictionary<string, object>();
    }

    public class ReturnAutoComplete
    {
        public string id_value { get; set; }
        public string tex_value { get; set; }
    }

    #endregion

    #region TableRequest (paginación)

    

    #endregion
    public class TableRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Dictionary<string, object> Filters { get; set; }
    }
}
