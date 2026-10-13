using System.Text.Json;
using MiApp.DTOs.DTOs.Radicacion.Terminar;
using Xunit;

namespace MiApp.DTOs.Tests;

public sealed class RadicationManagedDestinationPolicySerializationTests
{
    [Fact]
    public void ManagedPolicy_ExposesCanonicalTokenVersionWithoutInternalDestinationIds()
    {
        var dto = new RadicationCompletionPolicyDto
        {
            PolicyVersion = "managed-destination-v1",
            Mode = "WorkflowManagedDestination",
            Workflow = new RadicationCompletionWorkflowDto
            {
                TaskId = "501",
                TokenVersion = 900,
                ManagedDestinationPreview = new RadicationManagedDestinationPreviewDto
                {
                    DestinationLabel = "Gestión documental",
                    PreviewToken = "opaque"
                }
            },
            NextAction = new RadicationCompletionNextActionDto
            {
                Operation = "CompleteWorkflowTask",
                CommandUri = "/api/workflow/tareas/501/terminaciones"
            }
        };

        var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var document = JsonDocument.Parse(json);
        var workflow = document.RootElement.GetProperty("workflow");

        Assert.Equal(900, workflow.GetProperty("tokenVersion").GetInt64());
        Assert.Equal("opaque", workflow.GetProperty("managedDestinationPreview")
            .GetProperty("previewToken").GetString());
        Assert.DoesNotContain("idUsuarioDestino", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("idGrupoDestino", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("idActividadDestino", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("idRespuesta", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("idPlantilla", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alias", json, StringComparison.OrdinalIgnoreCase);
    }
}
