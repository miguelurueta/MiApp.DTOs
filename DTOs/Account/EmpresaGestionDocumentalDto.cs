using System.ComponentModel.DataAnnotations;

namespace MiApp.DTOs.Account
{
    public class EmpresaGestionDocumentalDto
    {
        public int IdEmpresa { get; set; }
        public string? NitEmpresa { get; set; }
        public string? RazonSocialEmpresa { get; set; }
        public string? DireccionEmpresa { get; set; }
        public string? ReplegalEmpresa { get; set; }
        public int CodigoOrganicoActivo { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string? TelefonosEmpresa { get; set; }
        public int EstadoEmpresa { get; set; }
        public string? CodigoCamara { get; set; }
        public string? ValidaVisorExpres { get; set; }
    }


}
