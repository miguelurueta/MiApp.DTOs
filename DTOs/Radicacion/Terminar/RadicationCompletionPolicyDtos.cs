namespace MiApp.DTOs.DTOs.Radicacion.Terminar;

public sealed class RadicationCompletionPolicyDto
{
    public string PolicyVersion { get; init; } = "1.0";

    public string Mode { get; init; } = string.Empty;

    public RadicationCompletionActionDto Action { get; init; } = new();

    public RadicationCompletionWorkflowDto? Workflow { get; init; }

    public RadicationCompletionNextActionDto? NextAction { get; init; }
}

public sealed class RadicationCompletionActionDto
{
    public string Key { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;

    public bool RequiresConfirmation { get; init; }

    public string? ConfirmationMessage { get; init; }
}

public sealed class RadicationCompletionWorkflowDto
{
    public string TaskId { get; init; } = string.Empty;

    public long TokenVersion { get; init; }

    public string? TransitionsPreviewUri { get; init; }

    public RadicationManagedDestinationPreviewDto? ManagedDestinationPreview { get; init; }
}

public sealed class RadicationManagedDestinationPreviewDto
{
    public string? DestinationLabel { get; init; }

    public string PreviewToken { get; init; } = string.Empty;
}

public sealed class RadicationCompletionNextActionDto
{
    public string Operation { get; init; } = string.Empty;

    public string? CommandUri { get; init; }
}
