using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using Xunit;

namespace MiApp.DTOs.Tests;

public sealed class ExpedienteEditContractSerializationTests
{
    [Fact]
    public void EditModel_AddsResponsibleIdentificationWithoutRemovingExistingFields()
    {
        var dto = new ExpedienteEditModelDto
        {
            Expediente = new ExpedienteEditDetalleDto
            {
                IdExpediente = 330,
                CodigoUnico = "EXP-330",
                NombreResponsable = "Responsable histórico",
                IdentificacionResponsable = "123456",
                RowVersion = "opaque-token"
            }
        };

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(dto));
        var expediente = document.RootElement.GetProperty("expediente");

        Assert.Equal("123456", expediente.GetProperty("identificacionResponsable").GetString());
        Assert.Equal("Responsable histórico", expediente.GetProperty("nombreResponsable").GetString());
        Assert.Equal("opaque-token", expediente.GetProperty("rowVersion").GetString());
        Assert.True(expediente.TryGetProperty("idExpediente", out _));
        Assert.True(expediente.TryGetProperty("codigoUnico", out _));

        using var detailDocument = JsonDocument.Parse(
            JsonSerializer.Serialize(new ExpedienteDetalleDto()));
        var expectedNames = detailDocument.RootElement.EnumerateObject()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.Ordinal);
        var actualNames = expediente.EnumerateObject()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Equal(expectedNames.OrderBy(name => name), actualNames.OrderBy(name => name));
    }

    [Fact]
    public void GeneralDetail_ExposesTextualResponsibleWithoutRelationalId()
    {
        var dto = new ExpedienteDetalleDto
        {
            IdExpediente = 330,
            CodigoUnico = "EXP-330",
            NombreResponsable = "Responsable histórico",
            IdentificacionResponsable = "123456"
        };

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(dto));

        Assert.Equal("123456", document.RootElement.GetProperty("identificacionResponsable").GetString());
        Assert.False(document.RootElement.TryGetProperty("idResponsable", out _));
        Assert.Equal("Responsable histórico",
            document.RootElement.GetProperty("nombreResponsable").GetString());
    }

    [Fact]
    public void EditModel_AcceptsLegacyDetailDuringCompatibleRepositorySequence()
    {
        ExpedienteDetalleDto legacyDetail = new()
        {
            IdExpediente = 330,
            CodigoUnico = "EXP-330",
            NombreResponsable = "Responsable histórico",
            RowVersion = "opaque-token"
        };

        var dto = new ExpedienteEditModelDto
        {
            Expediente = legacyDetail
        };

        Assert.Equal(330, dto.Expediente.IdExpediente);
        Assert.Equal("EXP-330", dto.Expediente.CodigoUnico);
        Assert.Equal("Responsable histórico", dto.Expediente.NombreResponsable);
        Assert.Equal("opaque-token", dto.Expediente.RowVersion);
        Assert.Null(dto.Expediente.IdentificacionResponsable);
    }
}
