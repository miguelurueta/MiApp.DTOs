using System.Collections.Generic;

namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class AlmacenarDocumentoRequest
    {
        public required string NombreGabinete { get; init; }
        public required string RutaTemporalId { get; init; }
        public required string NombreDocumento { get; init; }
        public required string RequestId { get; init; }
        public required IReadOnlyList<DocumentoEntradaDto> Documentos { get; init; }
        public IReadOnlyList<CampoIndexacionDto> CamposIndexacion { get; init; } = new List<CampoIndexacionDto>();
        public InventarioDocumentalDto? Inventario { get; init; }
        public TrdStorageDto? Trd { get; init; }
        public ExpedienteStorageDto? Expediente { get; init; }
        public WorkflowStorageDto? Workflow { get; init; }
        public AnexoRespuestaStorageDto? AnexoRespuesta { get; init; }
        public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; init; }
        public string? FullText { get; init; }
        public int NumeroPaginasDeclaradas { get; init; }
    }
}
