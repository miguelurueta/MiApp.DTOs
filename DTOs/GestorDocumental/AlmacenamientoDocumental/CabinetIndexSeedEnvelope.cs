using System.Text.Json;

namespace MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class CabinetIndexSeedEnvelope
    {
        public string? SourceModule { get; init; }
        public string? ProviderKey { get; init; }
        public string? Version { get; init; }
        public JsonElement? Payload { get; init; }
    }
}
