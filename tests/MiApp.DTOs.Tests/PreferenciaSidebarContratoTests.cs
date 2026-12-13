using System.Text.Json;
using System.Text.Json.Serialization;
using MiApp.DTOs.DTOs.Account.Preferencias.Sidebar;
using Xunit;

namespace MiApp.DTOs.Tests;

public sealed class PreferenciaSidebarContratoTests
{
    public static IEnumerable<object[]> SolicitudesInvalidas()
    {
        string[] casos = ["null", "[]", "{}", "\"texto\"",
            "{\"sidebarColor\":\"blue\",\"sidebarPattern\":\"none\"}",
            "{\"sidebarColor\":null,\"sidebarPattern\":\"none\",\"expectedRevision\":0}",
            "{\"sidebarPattern\":\"none\",\"expectedRevision\":0}",
            "{\"sidebarColor\":\"blue\",\"expectedRevision\":0}"];
        foreach (var caso in casos) yield return [caso];
        foreach (var revision in new[] { "null", "\"0\"", "-1", "2147483648", "0.5", "true", "0.0", "1e0" })
            yield return [$"{{\"sidebarColor\":\"blue\",\"sidebarPattern\":\"none\",\"expectedRevision\":{revision}}}"];
        foreach (var adicional in new[] { "usuarioId", "empresaId", "connection", "updatedAt", "SidebarColor" })
            yield return [$"{{\"sidebarColor\":\"blue\",\"sidebarPattern\":\"none\",\"expectedRevision\":0,\"{adicional}\":1}}"];
        foreach (var duplicado in new[] { "\"sidebarColor\":\"blue\"", "\"sidebarPattern\":\"none\"", "\"expectedRevision\":0" })
            yield return [$"{{\"sidebarColor\":\"blue\",\"sidebarPattern\":\"none\",\"expectedRevision\":0,{duplicado}}}"];
    }

    [Theory]
    [MemberData(nameof(SolicitudesInvalidas))]
    public void RechazaContratoIncompletoAmbiguoOConSelectores(string json)
    {
        var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GuardarPreferenciaSidebarSolicitud>(json, opciones));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(int.MaxValue)]
    public void AceptaRevisionExplicitaYConservaNombres(int revision)
    {
        var solicitud = JsonSerializer.Deserialize<GuardarPreferenciaSidebarSolicitud>(
            $"{{\"expectedRevision\":{revision},\"sidebarPattern\":\"geometry\",\"sidebarColor\":\"lightBlue\"}}")!;
        Assert.Equal(revision, solicitud.ExpectedRevision);
        Assert.Equal("lightBlue", solicitud.SidebarColor);
        Assert.Equal("geometry", solicitud.SidebarPattern);
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(solicitud));
        Assert.Equal(3, json.RootElement.EnumerateObject().Count());
        Assert.Equal(revision, json.RootElement.GetProperty("expectedRevision").GetInt32());
    }

    [Fact]
    public void RespuestaAusenteConservaFechaNullConOpcionesGlobales()
    {
        var opciones = new JsonSerializerOptions { PropertyNamingPolicy = null, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(new PreferenciaSidebarRespuesta(), opciones));
        Assert.Equal(new[] { "sidebarColor", "sidebarPattern", "revision", "updatedAt" }, json.RootElement.EnumerateObject().Select(p => p.Name));
        Assert.Equal("blue", json.RootElement.GetProperty("sidebarColor").GetString());
        Assert.Equal("none", json.RootElement.GetProperty("sidebarPattern").GetString());
        Assert.Equal(0, json.RootElement.GetProperty("revision").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("updatedAt").ValueKind);
    }

    [Fact]
    public void RespuestaPersistidaSerializaFechaUtc()
    {
        var respuesta = new PreferenciaSidebarRespuesta { SidebarColor = "violet", SidebarPattern = "school", Revision = 4,
            UpdatedAt = new DateTime(2026, 12, 13, 15, 20, 25, DateTimeKind.Utc) };
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(respuesta));
        Assert.Equal("2026-12-13T15:20:25Z", json.RootElement.GetProperty("updatedAt").GetString());
        Assert.Equal(4, json.RootElement.GetProperty("revision").GetInt32());
    }
}
