using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.CuentasPorCobrar
{
    [Table("Cobradores")]
    public class Cobrador
    {
        [Key]
        [StringLength(20)]
        public string cedula { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre { get; set; }

        [StringLength(200)]
        public string? direccion { get; set; }

        [StringLength(20)]
        public string? telefono { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal comision_porcentaje { get; set; }

        public bool estado { get; set; } = true;

        public DateTime fecha_ingreso { get; set; } = DateTime.Now;

        public virtual ICollection<DetallePago> PagosRealizados { get; set; } = new List<DetallePago>();
    }
}
