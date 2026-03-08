using MiApp.DTOs.DTOs.UI.MuiTable;

namespace MiApp.DTOs.DTOs.Radicacion.ConsultaRadicacion
{
    /// <summary>
    /// Estructura de columna dinamica para coincidencias de radicados.
    /// </summary>
    public sealed class CamposConsultaCoinsidenciaRadicadosDTO
    {
        public string Key { get; set; } = string.Empty;
        public string ColumnName { get; set; } = string.Empty;
        public string HeaderName { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool Visible { get; set; } = true;

        public UiColumnDto ToUiColumnDto()
        {
            return new UiColumnDto
            {
                Key = Key,
                ColumnName = ColumnName,
                HeaderName = HeaderName,
                Order = Order,
                Visible = Visible,
                Sortable = true,
                DataType = "text",
                RenderType = "grid_text",
                Width = 180,
                Align = "left",
                IsActionColumn = false
            };
        }
    }
}
