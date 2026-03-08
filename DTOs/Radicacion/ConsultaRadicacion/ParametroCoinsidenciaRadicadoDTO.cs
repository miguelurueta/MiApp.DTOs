namespace MiApp.DTOs.DTOs.Radicacion.ConsultaRadicacion
{
    /// <summary>
    /// Parametros de consulta para coincidencias de radicados.
    /// </summary>
    public sealed class ParametroCoinsidenciaRadicadoDTO
    {
        public string TextoBuscado { get; set; } = string.Empty;
        public int TipoModuloDeConsulta { get; set; }
    }
}
