using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Inventarios
{
    [Table("TipoMovimientoInventario")]
    public class TipoMovimientoInventario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Codigo_tipo { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        public int Signo { get; set; } // -1 para egresos, +1 para ingresos 

        public bool Estado { get; set; } = true;
    }
}
