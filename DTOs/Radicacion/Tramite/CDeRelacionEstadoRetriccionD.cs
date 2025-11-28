using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.DTOs.DTOs.Radicacion.Tramite
{
    public class CDeRelacionEstadoRetriccionD
    {
        [Key]
        [Column("IdRestriTipoDestInterno")]
        public int IdRestriTipoDestInterno { get; set; }

        [Required]
        [Column("IdTipoRestriccion")]
        public int IdTipoRestriccion { get; set; }

        [Required]
        [StringLength(255)]
        [Column("DescripcionTipo")]
        public string DescripcionTipo { get; set; }

        [Required]
        [Column("MoluloRadicacion")]
        public int MoluloRadicacion { get; set; }

        [Required]
        [Column("ModuloRadicacionSimple")]
        public int ModuloRadicacionSimple { get; set; }

        [Required]
        [Column("ModuloRadicacionInterna")]
        public int ModuloRadicacionInterna { get; set; }
    }
}
