using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Entities.Facturacion;

namespace Backend.Entities.CuentasPorCobrar
{
    [Table("CabeceraCuentasPorCobrar")]
    public class CabeceraCuentasPorCobrar
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_cuenta { get; set; }

        [Required]
        public int numero_factura { get; set; }

        [Required]
        public DateTime fecha_factura { get; set; }

        [Required]
        [Column(TypeName = "decimal(12, 2)")]
        public decimal valor_factura { get; set; }

        [Required]
        [StringLength(20)]
        public string ruc_cliente { get; set; }

        [Required]
        [Column(TypeName = "decimal(12, 2)")]
        public decimal saldo_pendiente { get; set; }

        [StringLength(20)]
        public string estado { get; set; } = "PENDIENTE";

        [ForeignKey("numero_factura")]
        public virtual CabeceraFactura Factura { get; set; }

        [ForeignKey("ruc_cliente")]
        public virtual Cliente Cliente { get; set; }

        public virtual ICollection<DetallePago> Pagos { get; set; } = new List<DetallePago>();
    }
}
