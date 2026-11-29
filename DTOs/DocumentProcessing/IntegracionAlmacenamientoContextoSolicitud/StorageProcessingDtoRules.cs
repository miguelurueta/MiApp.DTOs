namespace MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Límites sintácticos compartidos; no sustituyen metadatos, autorización ni política del servidor.</summary>
public static class StorageProcessingDtoRules
{
    public const string PatronGabinete = @"\A[A-Za-z0-9_]{1,80}\z";
    public const string EstadosIntencion = @"\A(waiting_physical_confirmation|ready|paused|dispatched|completed|failed|cancelled|obsolete)\z";
}
