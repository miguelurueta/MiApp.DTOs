namespace MiApp.DTOs.DTOs.Workflow.Terminar;

public enum ConnectorSourceDto { Ruta = 1, Flujo = 2 }

public sealed record ConnectorRuleSetDto(
    bool? RequiresResponse,
    bool? RequiresAuthorization,
    bool? RequiresDigitalSignatureAuthorization,
    bool? CopiesStructure,
    bool? AssignsCaseFile,
    bool? RequiresDigitalSignature,
    bool? ValidatesBalancing,
    bool? CopiesCompleteStructure,
    IReadOnlySet<string> IndeterminateRules,
    IReadOnlyDictionary<string, string> Traceability);

public sealed record ResolvedTransitionConnectorDto(
    long Id,
    int SourceActivityId,
    int DestinationActivityId,
    int? SourceFlowActivityId,
    int? DestinationFlowActivityId,
    string? Name,
    string? Type,
    int Priority,
    ConnectorSourceDto Source,
    bool PermissionEffective,
    ConnectorRuleSetDto Rules);

public sealed record ConnectorRuleViolationDto(
    string Code,
    string UserMessage,
    string Rule,
    string Severity,
    IReadOnlyDictionary<string, string>? Metadata = null);

public sealed record ConnectorRuleValidationResultDto(
    ResolvedTransitionConnectorDto Connector,
    bool Allowed,
    IReadOnlyList<ConnectorRuleViolationDto> Violations,
    IReadOnlyList<string> SatisfiedRequirements,
    IReadOnlyList<string> PendingRequirements);
