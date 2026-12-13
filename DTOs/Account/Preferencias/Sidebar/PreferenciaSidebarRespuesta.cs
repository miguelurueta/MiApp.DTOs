using System.Text.Json.Serialization;

namespace MiApp.DTOs.DTOs.Account.Preferencias.Sidebar;

/// <summary>Configuración visible; revisión cero y fecha null representan ausencia persistida.</summary>
public sealed class PreferenciaSidebarRespuesta
{
    [JsonPropertyName("sidebarColor")]
    public string SidebarColor { get; set; } = "blue";
    [JsonPropertyName("sidebarPattern")]
    public string SidebarPattern { get; set; } = "none";
    [JsonPropertyName("revision")]
    public int Revision { get; set; }
    [JsonPropertyName("updatedAt")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public DateTime? UpdatedAt { get; set; }
}
