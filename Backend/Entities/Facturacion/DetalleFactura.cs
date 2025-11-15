using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Entities.Inventarios;

namespace Backend.Entities.Facturacion
{
    [Table("DetalleFactura")]
    public class DetalleFactura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_detalle { get; set; }

        [Required]
        public int numero_factura { get; set; }

        [Required]
        public int codigo_articulo { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal precio_unitario { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column(TypeName = "decimal(20, 4)")] // Tipo de dato para el subtotal calculado
        public decimal subtotal { get; set; }

        [ForeignKey("numero_factura")]
        public virtual CabeceraFactura CabeceraFactura { get; set; }

        [ForeignKey("codigo_articulo")]
        public virtual Articulo Articulo { get; set; }
    }
}
