namespace MiApp.DTOs.DTOs.Radicacion.ConsultaRadicacion
{
    /// <summary>
    /// Fila de coincidencia de radicado para construir tabla dinamica.
    /// </summary>
    public sealed class CoinsidenciaRadicadoDTO
    {
        public string Id { get; set; } = string.Empty;
        public Dictionary<string, object?> Valores { get; set; } = [];
    }
}
