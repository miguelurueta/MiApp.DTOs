using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;

public sealed record ContextoPreparacionDto(
    [property: JsonPropertyName("idRespuestaRadicado")] long IdRespuestaRadicado,
    [property: JsonPropertyName("idTareaWf")] long IdTareaWf,
    [property: JsonPropertyName("radicado")] string Radicado,
    [property: JsonPropertyName("destinatario")] string? Destinatario,
    [property: JsonPropertyName("fechaVence")] DateTime FechaVence);

public sealed record OpcionPreparacionDto(
    [property: JsonPropertyName("valorInicial")] bool ValorInicial,
    [property: JsonPropertyName("aplicable")] bool Aplicable,
    [property: JsonPropertyName("obligatoria")] bool Obligatoria,
    [property: JsonPropertyName("editable")] bool Editable,
    [property: JsonPropertyName("razon")] string Razon);

public sealed record PoliticaPreparacionDto(
    [property: JsonPropertyName("envioElectronico")] OpcionPreparacionDto EnvioElectronico,
    [property: JsonPropertyName("firmaDigitalPdf")] OpcionPreparacionDto FirmaDigitalPdf,
    [property: JsonPropertyName("centroEnvio")] OpcionPreparacionDto CentroEnvio,
    [property: JsonPropertyName("correoCertificado")] bool? CorreoCertificado,
    [property: JsonPropertyName("canalElectronicoOperativo")] bool CanalElectronicoOperativo);

public sealed record CorreoPrincipalPreparacionDto(
    [property: JsonPropertyName("valor")] string? Valor,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("soloLectura")] bool SoloLectura = true);

public sealed record FirmantePreparacionDto(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("nombre")] string Nombre,
    [property: JsonPropertyName("cargo")] string Cargo);

public sealed record TipoRespuestaPreparacionDto(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("descripcion")] string Descripcion);

public sealed record BloqueoPreparacionDto(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("userMessage")] string UserMessage);

public sealed record SolicitudPreparacionDto(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("versionDocumentoVerificada")] bool VersionDocumentoVerificada);

public sealed record AprobacionPreparacionDto(
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("requerida")] bool? Requerida,
    [property: JsonPropertyName("solicitudes")] IReadOnlyList<SolicitudPreparacionDto> Solicitudes);

public sealed record PreparacionRespuestaDto
{
    [JsonPropertyName("contexto")] public required ContextoPreparacionDto Contexto { get; init; }
    [JsonPropertyName("correoPrincipal")] public required CorreoPrincipalPreparacionDto CorreoPrincipal { get; init; }
    [JsonPropertyName("aprobacion")] public required AprobacionPreparacionDto Aprobacion { get; init; }
    [JsonPropertyName("firmantes")] public IReadOnlyList<FirmantePreparacionDto> Firmantes { get; init; } = [];
    [JsonPropertyName("firmanteSeleccionadoId")] public long? FirmanteSeleccionadoId { get; init; }
    [JsonPropertyName("razonSeleccionFirmante")] public required string RazonSeleccionFirmante { get; init; }
    [JsonPropertyName("tiposRespuesta")] public IReadOnlyList<TipoRespuestaPreparacionDto> TiposRespuesta { get; init; } = [];
    [JsonPropertyName("politica")] public required PoliticaPreparacionDto Politica { get; init; }
    [JsonPropertyName("referenciaPreparacion")] public required string ReferenciaPreparacion { get; init; }
    [JsonPropertyName("bloqueos")] public IReadOnlyList<BloqueoPreparacionDto> Bloqueos { get; init; } = [];
    [JsonPropertyName("puedeConfirmar")] public bool PuedeConfirmar => false;
}
