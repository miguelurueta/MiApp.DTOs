namespace MiApp.DTOs.DTOs.UI.MuiTable
{
    /// <summary>
    /// Generic dynamic table response with configuration and rows.
    /// </summary>
    public sealed class DynamicUiTableDto
    {
        public string TableId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<UiColumnDto> Columns { get; set; } = [];
        public List<UiRowDto> Rows { get; set; } = [];
        public List<UiActionDto> ToolbarActions { get; set; } = [];
        public List<UiActionDto> BulkActions { get; set; } = [];
        public List<UiActionDto> RowActions { get; set; } = [];
        public List<UiCellActionDto> CellActions { get; set; } = [];
        public List<UiActionDto> MenuActions { get; set; } = [];
        public List<string> UserClaims { get; set; } = [];
        public PaginationDto? Pagination { get; set; }
        public SortingDto? Sorting { get; set; }
    }

    /// <summary>
    /// Dynamic table response with only rows and paging.
    /// </summary>
    public sealed class DynamicUiRowsOnlyDto
    {
        public string TableId { get; set; } = string.Empty;
        public List<UiRowDto> Rows { get; set; } = [];
        public PaginationDto? Pagination { get; set; }
    }

    /// <summary>
    /// Query request for dynamic table.
    /// </summary>
    public sealed class DynamicUiTableQueryRequestDto
    {
        public string TableId { get; set; } = string.Empty;
        public string DefaultDbAlias { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string SortField { get; set; } = string.Empty;
        public string SortDir { get; set; } = "asc";
        public string Search { get; set; } = string.Empty;
        public bool IncludeConfig { get; set; } = true;
        public bool UseColumnConfigFromDb { get; set; } = true;
        public List<UiColumnDto>? FixedColumns { get; set; }
        public List<string> UserClaims { get; set; } = [];
    }

    /// <summary>
    /// Action execution request for dynamic table.
    /// </summary>
    public sealed class ExecuteUiActionRequestDto
    {
        public string TableId { get; set; } = string.Empty;
        public string ActionId { get; set; } = string.Empty;
        public string DefaultDbAlias { get; set; } = string.Empty;
        public string? RowId { get; set; }
        public string? ColumnKey { get; set; }
        public List<string>? SelectedRowIds { get; set; }
        public Dictionary<string, object?>? Payload { get; set; }
        public List<string> UserClaims { get; set; } = [];
    }

    /// <summary>
    /// Column configuration interpreted by frontend adapters such as MUI DataGrid or Ant Design Table.
    /// </summary>
    public sealed class UiColumnDto
    {
        /// <summary>
        /// Stable column identifier. Maps naturally to `field` in MUI and `key` in Ant Design.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Backend/source field name. Frontends may map this to `dataIndex` when needed.
        /// </summary>
        public string ColumnName { get; set; } = string.Empty;

        /// <summary>
        /// Explicit alias for adapters that consume Ant Design `dataIndex`.
        /// Backend normalization should derive it from `ColumnName` or `Key` when omitted.
        /// </summary>
        public string DataIndex { get; set; } = string.Empty;

        /// <summary>
        /// Backward-compatible alias for consumers that still expect AG Grid style `field`.
        /// Resolves to `DataIndex`, `ColumnName`, or `Key`.
        /// </summary>
        public string Field
        {
            get => !string.IsNullOrWhiteSpace(DataIndex)
                ? DataIndex
                : !string.IsNullOrWhiteSpace(ColumnName)
                    ? ColumnName
                    : Key;
            set => DataIndex = value;
        }

        /// <summary>
        /// Human-readable title. Maps naturally to `headerName` in MUI and `title` in Ant Design.
        /// </summary>
        public string HeaderName { get; set; } = string.Empty;

        /// <summary>
        /// Explicit alias for adapters that consume Ant Design `title`.
        /// Backend normalization should derive it from `HeaderName` when omitted.
        /// </summary>
        public string Title { get; set; } = string.Empty;
        public string DataType { get; set; } = "text";

        /// <summary>
        /// Semantic rendering hint, not a hard dependency on any UI framework.
        /// Existing values like `grid_text`, `grid_datetime`, and `grid_chip` remain valid aliases.
        /// </summary>
        public string RenderType { get; set; } = "grid_text";
        public bool Visible { get; set; } = true;
        public bool Sortable { get; set; } = true;
        public int Order { get; set; }
        public int Width { get; set; } = 120;
        public string Align { get; set; } = "left";
        public bool IsActionColumn { get; set; }
        public bool Filterable { get; set; } = true;
        public string FilterType { get; set; } = "text";
        public string? Pinned { get; set; }
        public bool? LockPinned { get; set; }

        /// <summary>
        /// Backward-compatible alias for AG Grid filter identifiers derived from `FilterType`.
        /// </summary>
        public string AgGridFilterType
        {
            get => FilterType switch
            {
                "text" => "agTextColumnFilter",
                "date" => "agDateColumnFilter",
                "datetime" => "agDateColumnFilter",
                "select" => "agSetColumnFilter",
                "number" => "agNumberColumnFilter",
                "none" => "none",
                _ => "agTextColumnFilter"
            };
            set => FilterType = value switch
            {
                "agTextColumnFilter" => "text",
                "agDateColumnFilter" => "date",
                "agSetColumnFilter" => "select",
                "agNumberColumnFilter" => "number",
                "none" => "none",
                _ => FilterType
            };
        }
        public List<UiFilterOptionDto>? FilterOptions { get; set; }
    }

    /// <summary>
    /// Row payload for dynamic table.
    /// </summary>
    public sealed class UiRowDto
    {
        public string Id { get; set; } = string.Empty;
        public Dictionary<string, object?> Values { get; set; } = [];
        public Dictionary<string, object?>? Meta { get; set; }
    }

    /// <summary>
    /// Generic action definition interpreted by frontend adapters independently from the UI library.
    /// </summary>
    public sealed class UiActionDto
    {
        public string ActionId { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// Logical placement of the action (`toolbar`, `bulk`, `row`).
        /// </summary>
        public string Placement { get; set; } = "row";

        /// <summary>
        /// Suggested visual presentation (`button`, `menu_item`, `icon`).
        /// Frontend adapters choose the concrete component.
        /// </summary>
        public string Presentation { get; set; } = "button";

        /// <summary>
        /// Semantic action behavior such as `api_call`, `navigate`, `modal`, `download`, `emit`, or `custom`.
        /// </summary>
        public string Behavior { get; set; } = "api_call";
        public Dictionary<string, object?>? BehaviorConfig { get; set; }
        public DynamicUiActionRequestDto? Request { get; set; }
        public string? Icon { get; set; }
        public string? Tone { get; set; }
        public bool RequiresConfirm { get; set; }
        public string? ConfirmTitle { get; set; }
        public string? ConfirmMessage { get; set; }
        public List<string>? RequiredClaimsAny { get; set; }
        public List<string>? RequiredClaimsAll { get; set; }
        public string? ClaimKey { get; set; }
        public List<RowRuleDto>? Rules { get; set; }
        public List<UiActionDto>? Children { get; set; }
        public bool IsDivider { get; set; }
    }

    /// <summary>
    /// Action bound to a specific column.
    /// </summary>
    public sealed class UiCellActionDto
    {
        public string ColumnKey { get; set; } = string.Empty;
        public UiActionDto Action { get; set; } = new();
    }

    /// <summary>
    /// Defines how frontend should build the action request from row values.
    /// </summary>
    public sealed class DynamicUiActionRequestDto
    {
        public string? RowIdField { get; set; }
        public Dictionary<string, string>? PayloadFields { get; set; }
    }

    /// <summary>
    /// Rule for row or cell action visibility.
    /// </summary>
    public sealed class RowRuleDto
    {
        public string Type { get; set; } = "equals";
        public string Field { get; set; } = string.Empty;
        public string? Value { get; set; }
        public List<string>? Values { get; set; }
    }

    /// <summary>
    /// Optional predefined filter option for frontend adapters.
    /// </summary>
    public sealed class UiFilterOptionDto
    {
        public string Text { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// Pagination payload.
    /// </summary>
    public sealed class PaginationDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public int Total { get; set; }
    }

    /// <summary>
    /// Sorting payload.
    /// </summary>
    public sealed class SortingDto
    {
        public string SortField { get; set; } = string.Empty;
        public string SortDir { get; set; } = "asc";
    }
}
