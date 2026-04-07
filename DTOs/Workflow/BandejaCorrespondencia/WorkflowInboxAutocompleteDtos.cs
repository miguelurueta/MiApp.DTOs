namespace MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia
{
    public sealed class WorkflowInboxAutocompleteRequestDto
    {
        public string? Search { get; set; }
        public int? Limit { get; set; }
    }

    public sealed class WorkflowInboxAutocompleteResponseDto
    {
        public IReadOnlyList<WorkflowInboxAutocompleteItemDto> Items { get; set; } = [];
    }

    public sealed class WorkflowInboxAutocompleteItemDto
    {
        public string Value { get; set; } = string.Empty;
        public string? Label { get; set; }
        public string? Field { get; set; }
    }
}
