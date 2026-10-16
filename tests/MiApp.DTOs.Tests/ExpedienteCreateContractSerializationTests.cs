using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using Xunit;

namespace MiApp.DTOs.Tests;

public sealed class ExpedienteCreateContractSerializationTests
{
    [Fact]
    public void Defaults_ExposeNineApprovedValuesWithoutResponsibleId()
    {
        var dto = new ExpedienteCreateDefaultsDto
        {
            IdOrganigrama = 1,
            IdArea = 2,
            IdInstrumento = 3,
            IdCiclo = 4,
            IdTipoExpediente = 5,
            IdTipoUnidadDocumental = 6,
            IdFondo = 7,
            IdUnidadConservacion = 8,
            FechaExtremaInicial = new DateTime(2026, 10, 16, 0, 0, 0, DateTimeKind.Utc)
        };

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(dto));
        var names = document.RootElement.EnumerateObject().Select(property => property.Name).ToHashSet();

        Assert.Equal(9, names.Count);
        Assert.Contains("idOrganigrama", names);
        Assert.Contains("idArea", names);
        Assert.Contains("idInstrumento", names);
        Assert.Contains("idCiclo", names);
        Assert.Contains("idTipoExpediente", names);
        Assert.Contains("idTipoUnidadDocumental", names);
        Assert.Contains("idFondo", names);
        Assert.Contains("idUnidadConservacion", names);
        Assert.Contains("fechaExtremaInicial", names);
        Assert.DoesNotContain("idResponsable", names);
    }

    [Fact]
    public void CreateAndEditRequests_ExposeOnlyTextualResponsible()
    {
        using var create = JsonDocument.Parse(JsonSerializer.Serialize(new CrearExpedienteRequestDto
        {
            NombreResponsable = "Responsable",
            IdentificacionResponsable = "123"
        }));
        using var edit = JsonDocument.Parse(JsonSerializer.Serialize(new EditarExpedienteRequestDto
        {
            NombreResponsable = "Responsable",
            IdentificacionResponsable = "123"
        }));

        Assert.Equal("Responsable", create.RootElement.GetProperty("nombreResponsable").GetString());
        Assert.Equal("123", create.RootElement.GetProperty("identificacionResponsable").GetString());
        Assert.False(create.RootElement.TryGetProperty("idResponsable", out _));
        Assert.False(edit.RootElement.TryGetProperty("idResponsable", out _));
    }

    [Theory]
    [InlineData(ExpedienteAutocompleteCampo.NombreExpediente, "nombreExpediente")]
    [InlineData(ExpedienteAutocompleteCampo.AliasExpediente, "aliasExpediente")]
    [InlineData(ExpedienteAutocompleteCampo.NombreResponsable, "nombreResponsable")]
    [InlineData(ExpedienteAutocompleteCampo.IdentificacionResponsable, "identificacionResponsable")]
    public void Autocomplete_SerializesClosedFieldNames(ExpedienteAutocompleteCampo campo, string expected)
    {
        var json = JsonSerializer.Serialize(new ExpedienteAutocompleteRequestDto { Campo = campo, Texto = "ab" });
        using var document = JsonDocument.Parse(json);

        Assert.Equal(expected, document.RootElement.GetProperty("campo").GetString());
        Assert.Equal(10, document.RootElement.GetProperty("limite").GetInt32());
        Assert.False(document.RootElement.TryGetProperty("tabla", out _));
        Assert.False(document.RootElement.TryGetProperty("columna", out _));
        Assert.False(document.RootElement.TryGetProperty("tenant", out _));
        Assert.False(document.RootElement.TryGetProperty("area", out _));
    }

    [Fact]
    public void AutocompleteResponse_UsesStableShapeAndRelatedResponsiblePair()
    {
        var dto = new ExpedienteAutocompleteResponseDto
        {
            Campo = ExpedienteAutocompleteCampo.NombreResponsable,
            HasMore = true,
            Items =
            [
                new ExpedienteAutocompleteItemDto
                {
                    Valor = "Responsable",
                    Etiqueta = "Responsable — 123",
                    NombreResponsable = "Responsable",
                    IdentificacionResponsable = "123"
                }
            ]
        };

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(dto));
        Assert.Equal("nombreResponsable", document.RootElement.GetProperty("campo").GetString());
        Assert.True(document.RootElement.GetProperty("hasMore").GetBoolean());
        var item = document.RootElement.GetProperty("items")[0];
        Assert.Equal("Responsable", item.GetProperty("valor").GetString());
        Assert.Equal("123", item.GetProperty("identificacionResponsable").GetString());
    }

    [Theory]
    [InlineData("a", 10, false)]
    [InlineData("ab", 0, false)]
    [InlineData("ab", 21, false)]
    [InlineData("ab", 20, true)]
    public void AutocompleteRequest_ValidatesTextAndLimit(string texto, int limite, bool expectedValid)
    {
        var dto = new ExpedienteAutocompleteRequestDto
        {
            Campo = ExpedienteAutocompleteCampo.NombreExpediente,
            Texto = texto,
            Limite = limite
        };

        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);
        Assert.Equal(expectedValid, valid);
    }

    [Fact]
    public void Autocomplete_RejectsUnknownEnumValue()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ExpedienteAutocompleteRequestDto>(
            "{\"campo\":\"tablaInterna\",\"texto\":\"ab\",\"limite\":10}"));
    }
}
