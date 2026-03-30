namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    public sealed class WorkflowDynamicColumnDefinitionDto
    {
        public string Key { get; set; } = string.Empty;
        public string ColumnName { get; set; } = string.Empty;
        public string SqlColumnName { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsVisible { get; set; }
        public bool IsSortable { get; set; }
        public bool IsFilterable { get; set; }
        public bool IsRadicadoField { get; set; }
        public bool IsTramiteField { get; set; }
        public bool IsFechaVenceField { get; set; }
        public bool IsBeneficiarioField { get; set; }
        public bool IsCodigoBarrasField { get; set; }
    }
}
