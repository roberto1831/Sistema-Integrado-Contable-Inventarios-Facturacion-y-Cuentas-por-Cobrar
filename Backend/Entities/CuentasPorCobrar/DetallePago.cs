using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.CuentasPorCobrar
{
    [Table("DetallePagos")]
    public class DetallePago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_pago { get; set; }

        [Required]
        public int id_cuenta { get; set; }

        public DateTime fecha_pago { get; set; } = DateTime.Now;

        [Required]
        public int codigo_forma { get; set; }

        [Required]
        [Column(TypeName = "decimal(12, 2)")]
        public decimal valor_pago { get; set; }

        [Required]
        [StringLength(20)]
        public string cedula_cobrador { get; set; }

        [StringLength(100)]
        public string? referencia { get; set; }

        [StringLength(255)]
        public string? observaciones { get; set; }

        [ForeignKey("id_cuenta")]
        public virtual CabeceraCuentasPorCobrar CabeceraCuentaPorCobrar { get; set; }

        [ForeignKey("codigo_forma")]
        public virtual FormaPago FormaPago { get; set; }

        [ForeignKey("cedula_cobrador")]
        public virtual Cobrador Cobrador { get; set; }
    }
}
