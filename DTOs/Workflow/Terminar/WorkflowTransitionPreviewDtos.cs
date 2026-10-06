namespace MiApp.DTOs.DTOs.Workflow.Terminar;

public sealed class WorkflowTransitionPreviewDto
{
    public long IdTarea { get; init; }
    public string EstadoTarea { get; init; } = string.Empty;
    public string TokenVersion { get; init; } = string.Empty;
    public WorkflowEffectiveRouteDto RutaEfectiva { get; init; } = new();
    public IReadOnlyList<WorkflowTransitionConnectorDto> Transiciones { get; init; } = [];
}

public sealed class WorkflowEffectiveRouteDto
{
    public int IdRuta { get; init; }
    public string NombreRuta { get; init; } = string.Empty;
    public int IdActividadActual { get; init; }
    public string NombreActividadActual { get; init; } = string.Empty;
}

public sealed class WorkflowTransitionConnectorDto
{
    public long IdConector { get; init; }
    public string ConnectorSource { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public WorkflowTransitionDestinationDto Destino { get; init; } = new();
    public bool Permitida { get; init; }
    public IReadOnlyList<WorkflowTransitionRequirementDto> Requisitos { get; init; } = [];
}

public sealed class WorkflowTransitionDestinationDto
{
    public string NombreActividad { get; init; } = string.Empty;
}

public sealed class WorkflowTransitionRequirementDto
{
    public string Codigo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public string Procedencia { get; init; } = "ConfiguracionWorkflow";
}
