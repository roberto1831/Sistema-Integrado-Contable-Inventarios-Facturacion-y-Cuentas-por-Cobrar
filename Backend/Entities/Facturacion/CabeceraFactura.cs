using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Entities.CuentasPorCobrar;

namespace Backend.Entities.Facturacion
{
    [Table("CabeceraFactura")]
    public class CabeceraFactura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int numero_factura { get; set; }

        public DateTime fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string ruc_cliente { get; set; }

        [Required]
        public int codigo_ciudad { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        public decimal subtotal { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        public decimal iva { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        public decimal total { get; set; }

        public bool estado { get; set; } = true;

        [ForeignKey("ruc_cliente")]
        public virtual Cliente Cliente { get; set; }

        [ForeignKey("codigo_ciudad")]
        public virtual CiudadEntrega CiudadEntrega { get; set; }

        public virtual ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
        public virtual ICollection<CabeceraCuentasPorCobrar> CuentasPorCobrar { get; set; } = new List<CabeceraCuentasPorCobrar>();
    }
}
