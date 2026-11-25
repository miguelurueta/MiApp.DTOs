using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Identifica la selección de tipología y el contexto que el servidor debe acreditar.</summary>
/// <remarks>El convertidor exige la presencia de la selección, incluso cuando su valor es null.</remarks>
[JsonConverter(typeof(ConvertidorActualizacionTipologiaWorkflowRadicacion))]
public sealed class ActualizarTipologiaWorkflowRadicacionRequestDto
{
    public string Contexto { get; init; } = string.Empty;
    public string NombreGabinete { get; init; } = string.Empty;
    public long? IdTipologiaDocumental { get; init; }
    public long? IdTareaWf { get; init; }
    public int? IdRutaWf { get; init; }
    public string? Radicado { get; init; }
    public string? Tipo { get; init; }
}

/// <summary>Aplica exclusivamente las reglas JSON de la petición nueva, sin cambiar opciones globales.</summary>
public sealed class ConvertidorActualizacionTipologiaWorkflowRadicacion
    : JsonConverter<ActualizarTipologiaWorkflowRadicacionRequestDto>
{
    private const string CodigoPeticionInvalida = "TIPDOC-UPD-REQUEST-INVALID";
    private static readonly HashSet<string> CamposPermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.Contexto),
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.NombreGabinete),
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdTipologiaDocumental),
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdTareaWf),
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdRutaWf),
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.Radicado),
        nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.Tipo)
    };
    private static readonly Regex PatronGabinete = new(@"\A[A-Za-z_][A-Za-z0-9_]{0,63}\z",
        RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));

    public override bool HandleNull => true;

    /// <summary>Lee un objeto JSON y rechaza selección omitida, duplicados y referencias incompatibles.</summary>
    /// <param name="reader">Lector situado en el inicio de la solicitud.</param>
    /// <param name="typeToConvert">Tipo de petición impuesto por JsonConverter.</param>
    /// <param name="options">Opciones recibidas del serializador; no se modifican.</param>
    /// <returns>Petición normalizada cuya selección estuvo presente en JSON.</returns>
    /// <exception cref="JsonException">El cuerpo no cumple el contrato de esta operación.</exception>
    public override ActualizarTipologiaWorkflowRadicacionRequestDto Read(
        ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var documento = JsonDocument.ParseValue(ref reader);
        var campos = LeerCamposUnicos(documento.RootElement);
        var contexto = LeerTexto(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.Contexto), true, 10)!.ToUpperInvariant();
        var gabinete = LeerTexto(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.NombreGabinete), true, 64)!;
        if (contexto is not ("WORKFLOW" or "RADICACION") || !PatronGabinete.IsMatch(gabinete)
            || !campos.ContainsKey(nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdTipologiaDocumental)))
            throw new JsonException(CodigoPeticionInvalida);

        var idTipologia = LeerIdentificador(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdTipologiaDocumental));
        var idTarea = LeerIdentificador(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdTareaWf));
        var idRuta = LeerIdentificador(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.IdRutaWf));
        var radicado = LeerTexto(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.Radicado), contexto == "RADICACION", 60);
        var tipo = LeerTexto(campos, nameof(ActualizarTipologiaWorkflowRadicacionRequestDto.Tipo), false, 8)?.ToLowerInvariant();
        ComprobarReferencias(contexto, idTarea, idRuta, tipo);

        return new ActualizarTipologiaWorkflowRadicacionRequestDto
        {
            Contexto = contexto, NombreGabinete = gabinete, IdTipologiaDocumental = idTipologia,
            IdTareaWf = idTarea, IdRutaWf = idRuta.HasValue ? checked((int)idRuta.Value) : null,
            Radicado = radicado, Tipo = tipo
        };
    }

    /// <summary>Serializa la selección presente y los identificadores del contexto con nombres estables.</summary>
    /// <param name="writer">Escritor del objeto de petición.</param>
    /// <param name="value">Petición que se enviará; puede contener una selección null explícita.</param>
    /// <param name="options">Opciones del serializador; no se modifican ni se aplican globalmente.</param>
    public override void Write(Utf8JsonWriter writer, ActualizarTipologiaWorkflowRadicacionRequestDto value,
        JsonSerializerOptions options)
    {
        if (value is null) throw new JsonException(CodigoPeticionInvalida);
        writer.WriteStartObject();
        writer.WriteString(nameof(value.Contexto), value.Contexto);
        writer.WriteString(nameof(value.NombreGabinete), value.NombreGabinete);
        EscribirIdentificador(writer, nameof(value.IdTipologiaDocumental), value.IdTipologiaDocumental);
        EscribirIdentificador(writer, nameof(value.IdTareaWf), value.IdTareaWf);
        EscribirIdentificador(writer, nameof(value.IdRutaWf), value.IdRutaWf);
        if (value.Radicado is not null) writer.WriteString(nameof(value.Radicado), value.Radicado);
        if (value.Tipo is not null) writer.WriteString(nameof(value.Tipo), value.Tipo);
        writer.WriteEndObject();
    }

    /// <summary>Obtiene las propiedades admitidas y detecta repeticiones sin distinguir mayúsculas.</summary>
    /// <param name="raiz">Objeto JSON de la petición.</param>
    /// <returns>Propiedades únicas que permanecen válidas mientras exista su JsonDocument.</returns>
    /// <exception cref="JsonException">El cuerpo no es objeto o contiene campos ajenos/repetidos.</exception>
    private static Dictionary<string, JsonElement> LeerCamposUnicos(JsonElement raiz)
    {
        if (raiz.ValueKind != JsonValueKind.Object) throw new JsonException(CodigoPeticionInvalida);
        var campos = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        foreach (var propiedad in raiz.EnumerateObject())
            if (!CamposPermitidos.Contains(propiedad.Name) || !campos.TryAdd(propiedad.Name, propiedad.Value))
                throw new JsonException(CodigoPeticionInvalida);
        return campos;
    }

    /// <summary>Lee texto de contrato, conservando ausencia/null solo en campos opcionales.</summary>
    /// <param name="campos">Propiedades admitidas de la solicitud.</param>
    /// <param name="nombre">Nombre publicado del campo.</param>
    /// <param name="obligatorio">Indica si el campo debe contener texto no vacío.</param>
    /// <param name="longitudMaxima">Límite de longitud del valor normalizado.</param>
    /// <returns>Texto sin espacios extremos o null para un campo opcional ausente/null.</returns>
    /// <exception cref="JsonException">Falta texto obligatorio o el valor tiene tipo/longitud inválidos.</exception>
    private static string? LeerTexto(Dictionary<string, JsonElement> campos, string nombre,
        bool obligatorio, int longitudMaxima)
    {
        if (!campos.TryGetValue(nombre, out var valor) || valor.ValueKind == JsonValueKind.Null)
        {
            if (obligatorio) throw new JsonException(CodigoPeticionInvalida);
            return null;
        }
        if (valor.ValueKind != JsonValueKind.String) throw new JsonException(CodigoPeticionInvalida);
        var texto = valor.GetString()!.Trim();
        if (texto.Length == 0 || texto.Length > longitudMaxima) throw new JsonException(CodigoPeticionInvalida);
        return texto;
    }

    /// <summary>Lee un entero positivo JSON sin aceptar strings, fracciones ni valores fuera de rango.</summary>
    /// <param name="campos">Propiedades admitidas de la solicitud.</param>
    /// <param name="nombre">Nombre del identificador que se leerá.</param>
    /// <returns>Identificador positivo o null para ausencia/null; la presencia obligatoria se controla aparte.</returns>
    /// <exception cref="JsonException">El identificador no es un entero positivo de 64 bits.</exception>
    private static long? LeerIdentificador(Dictionary<string, JsonElement> campos, string nombre)
    {
        if (!campos.TryGetValue(nombre, out var valor) || valor.ValueKind == JsonValueKind.Null) return null;
        if (valor.ValueKind != JsonValueKind.Number || !valor.TryGetInt64(out var id) || id <= 0)
            throw new JsonException(CodigoPeticionInvalida);
        return id;
    }

    /// <summary>Comprueba referencias estructurales por contexto sin sustituir la autorización del servidor.</summary>
    /// <param name="contexto">Contexto normalizado WORKFLOW o RADICACION.</param>
    /// <param name="idTarea">Identificador opcional de tarea.</param>
    /// <param name="idRuta">Hint de ruta cuya identidad validará el servidor.</param>
    /// <param name="tipo">Filtro opcional de dirección entrante/saliente.</param>
    /// <exception cref="JsonException">Falta tarea, la ruta excede su rango o se mezclan referencias incompatibles.</exception>
    private static void ComprobarReferencias(string contexto, long? idTarea, long? idRuta, string? tipo)
    {
        if (idRuta > int.MaxValue
            || (contexto == "WORKFLOW" && (!idTarea.HasValue || tipo is not null))
            || (contexto == "RADICACION" && (idTarea.HasValue || idRuta.HasValue))
            || (tipo is not null && tipo is not ("entrante" or "saliente")))
            throw new JsonException(CodigoPeticionInvalida);
    }

    /// <summary>Escribe un identificador o null explícito sin omitir la selección.</summary>
    /// <param name="writer">Escritor JSON de la petición.</param>
    /// <param name="nombre">Nombre publicado de la propiedad.</param>
    /// <param name="valor">Identificador opcional que se serializa.</param>
    private static void EscribirIdentificador(Utf8JsonWriter writer, string nombre, long? valor)
    {
        if (valor.HasValue) writer.WriteNumber(nombre, valor.Value);
        else writer.WriteNull(nombre);
    }
}
