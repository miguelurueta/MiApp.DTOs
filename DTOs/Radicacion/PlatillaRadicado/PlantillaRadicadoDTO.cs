using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.DTOs.DTOs.Radicacion.PlatillaRadicado
{
    // ============================
    // DTO RESULTADO
    // ============================
    public class TipoValidacionCampoResult
    {
        public string TipoScript { get; set; }= string.Empty;
        public int IdSCript { get; set; }
    }
    // =====================================================
    // Clase: class_detalle_plantilla_radicado
    // =====================================================
    public class class_detalle_plantilla_radicado
    {
        public int System_Plantilla_Radicado_id_Plantilla { get; set; }
        public string Campo_Plantilla { get; set; }
        public string Tipo_Campo { get; set; }
        public string Comportamiento_Campo { get; set; }
        public string Alias_Campo { get; set; }
        public int Orden_Campo { get; set; }
        public int Estado_Campo { get; set; }
        public string Descripcion_Campo { get; set; }
        public string Campo_Obligatorio { get; set; }
        public int campo_sistema { get; set; }
        public int ID_SCRIPT { get; set; }
        public string TIPO_SCRIPT { get; set; }
        public string COMBINACION_TECLA { get; set; }
        public string VALOR_SCRIPT { get; set; }
        public string ESTADO_ESCRIPT { get; set; }
        public string PLATAFORMA_SCRIPT { get; set; }
        public string ID_CAMPO_ASPNET { get; set; }
        public string TEXTO_CAMPO { get; set; }
        public string TEXTO_CAMPO_MODIFICADO { get; set; }
        public int estado_dinamico_estatico { get; set; }
        public int Campo_rad_interno { get; set; }
        public int Campo_rad_externo { get; set; }
        public int long_campo { get; set; }
    }

    // =====================================================
    // DTO: Campos_Plantilla
    // =====================================================
    public class Campos_Plantilla
    {
        public int System_Plantilla_Radicado_id_Plantilla { get; set; }
        public string Campo_Plantilla { get; set; }
        public string Tipo_Campo { get; set; }
        public int tam_campo { get; set; }
        public string Comportamiento_Campo { get; set; }
        public string Alias_Campo { get; set; }
        public int Orden_Campo { get; set; }
        public int Estado_Campo { get; set; }
        public string Descripcion_Campo { get; set; }
        public string Campo_Obligatorio { get; set; }
        public int campo_sistema { get; set; }
        public int ID_SCRIPT { get; set; }
        public string TIPO_SCRIPT { get; set; }
        public string COMBINACION_TECLA { get; set; }
        public string VALOR_SCRIPT { get; set; }
        public string ESTADO_ESCRIPT { get; set; }
        public string PLATAFORMA_SCRIPT { get; set; }
        public string ID_CAMPO_ASPNET { get; set; }
        public string TEXTO_CAMPO { get; set; }
        public string TEXTO_CAMPO_MODIFICADO { get; set; }
        public object VALUE_CAMPO { get; set; }
        public int estado_dinamico_estatico { get; set; }
        public int Campo_rad_interno { get; set; }
        public int Campo_rad_externo { get; set; }
        public int Campo_rad_simple { get; set; }
        public string TagSesion { get; set; }
        public int disable_campo { get; set; }
    }
    public class PlantillaRadicadoDTO
    {
        public int System_Plantilla_Radicado_id_Plantilla { get; set; }
        public string NOMBRE_PLANTILLA_RADICADO { get; set; }
        public string TIPO_PLANTILLA { get; set; }
        public int Permiso_Radicado { get; set; }
        public int Permiso_Consulta { get; set; }
    }
    public class CamposPlantillaDTO
    {
        public int System_Plantilla_Radicado_id_Plantilla { get; set; }
        public string Campo_Plantilla { get; set; }
        public string Tipo_Campo { get; set; }
        public int tam_campo { get; set; }
        public string Comportamiento_Campo { get; set; }
        public string Alias_Campo { get; set; }
        public int Orden_Campo { get; set; }
        public int Estado_Campo { get; set; }
        public string Descripcion_Campo { get; set; }
        public int Campo_Obligatorio { get; set; }
        public int campo_sistema { get; set; }
        public int ID_SCRIPT { get; set; }
        public string TIPO_SCRIPT { get; set; }
        public string COMBINACION_TECLA { get; set; }
        public string VALOR_SCRIPT { get; set; }
        public int ESTADO_ESCRIPT { get; set; }
        public string PLATAFORMA_SCRIPT { get; set; }
        public string ID_CAMPO_ASPNET { get; set; }
        public string TEXTO_CAMPO { get; set; }
        public string TEXTO_CAMPO_MODIFICADO { get; set; }
        public object VALUE_CAMPO { get; set; }
        public int estado_dinamico_estatico { get; set; }
        public int Campo_rad_interno { get; set; }
        public int Campo_rad_externo { get; set; }
        public int Campo_rad_simple { get; set; }
        public string TagSesion { get; set; }
        public int disable_campo { get; set; }
    }
}
