namespace MiApp.DTOs.DTOs.GestorDocumental.Documentos.FirmaElectronica
{
    public sealed class FirmaElectronicaDocumentoResponseDto
    {
        public long IdArchivo { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public bool FirmadoElectronico { get; init; }
        public long IdCertificado { get; init; }
    }
}
