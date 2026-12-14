using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.Account.Preferencias.Sidebar;

/// <summary>Par completo de preferencias y revisión sobre la que el usuario editó.</summary>
[JsonConverter(typeof(GuardarPreferenciaSidebarSolicitudConvertidor))]
public sealed class GuardarPreferenciaSidebarSolicitud
{
    [JsonPropertyName("sidebarColor")]
    public required string SidebarColor { get; init; }
    [JsonPropertyName("sidebarPattern")]
    public required string SidebarPattern { get; init; }
    [JsonPropertyName("expectedRevision")]
    public required int ExpectedRevision { get; init; }
}

/// <summary>Rechaza omisiones, tipos ambiguos y nombres adicionales o repetidos sin cambiar el JSON global.</summary>
public sealed class GuardarPreferenciaSidebarSolicitudConvertidor : JsonConverter<GuardarPreferenciaSidebarSolicitud>
{
    public override bool HandleNull => true;

    /// <summary>Lee exclusivamente los tres campos del contrato con sus tipos JSON exactos.</summary>
    /// <param name="reader">Lector situado al inicio del valor JSON.</param>
    /// <param name="typeToConvert">Tipo de solicitud impuesto por JsonConverter.</param>
    /// <param name="options">Opciones del consumidor; no flexibilizan este contrato.</param>
    /// <returns>Solicitud completa; JSON inválido produce JsonException sin copiar contenido del cliente.</returns>
    public override GuardarPreferenciaSidebarSolicitud Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new JsonException("Se requiere un objeto de preferencias completo.");
        string? color = null;
        string? patron = null;
        int? revision = null;
        var nombres = new HashSet<string>(StringComparer.Ordinal);
        foreach (var propiedad in document.RootElement.EnumerateObject())
        {
            if (!nombres.Add(propiedad.Name))
                throw new JsonException("La solicitud contiene campos repetidos.");
            switch (propiedad.Name)
            {
                case "sidebarColor" when propiedad.Value.ValueKind == JsonValueKind.String:
                    color = propiedad.Value.GetString();
                    break;
                case "sidebarPattern" when propiedad.Value.ValueKind == JsonValueKind.String:
                    patron = propiedad.Value.GetString();
                    break;
                case "expectedRevision" when propiedad.Value.ValueKind == JsonValueKind.Number
                    && propiedad.Value.TryGetInt32(out var valor) && valor >= 0:
                    revision = valor;
                    break;
                default:
                    throw new JsonException("La solicitud contiene campos o tipos no permitidos.");
            }
        }
        if (color is null || patron is null || revision is null)
            throw new JsonException("Se requieren color, patrón y revisión.");
        return new GuardarPreferenciaSidebarSolicitud
        {
            SidebarColor = color, SidebarPattern = patron, ExpectedRevision = revision.Value
        };
    }

    /// <summary>Escribe el contrato con nombres explícitos independientemente de la política global.</summary>
    /// <param name="writer">Destino JSON proporcionado por el framework.</param>
    /// <param name="value">Solicitud completa que se serializa.</param>
    /// <param name="options">Opciones del serializador; los nombres permanecen fijos.</param>
    public override void Write(Utf8JsonWriter writer, GuardarPreferenciaSidebarSolicitud value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("sidebarColor", value.SidebarColor);
        writer.WriteString("sidebarPattern", value.SidebarPattern);
        writer.WriteNumber("expectedRevision", value.ExpectedRevision);
        writer.WriteEndObject();
    }
}
