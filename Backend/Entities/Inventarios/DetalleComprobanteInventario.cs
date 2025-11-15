using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Inventarios
{
    [Table("DetalleComprobanteInventario")]
    public class DetalleComprobanteInventario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_detalle")] // CORREGIDO
        public int IdDetalle { get; set; }

        [Required]
        [Column("numero_comprobante")]
        public int NumeroComprobante { get; set; }

        [Required]
        [Column("codigo_articulo")] // CORREGIDO
        public int CodigoArticulo { get; set; }

        [Required]
        [Column("cantidad", TypeName = "decimal(10, 2)")] // CORREGIDO
        public decimal Cantidad { get; set; }

        [Required]
        [Column("precio_unitario", TypeName = "decimal(10, 2)")] // CORREGIDO
        public decimal PrecioUnitario { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("subtotal", TypeName = "decimal(20, 4)")] // CORREGIDO
        public decimal Subtotal { get; set; }

        [ForeignKey("NumeroComprobante")] // Apunta a la propiedad de C#
        public virtual CabeceraComprobanteInventario CabeceraComprobanteInventario { get; set; }

        [ForeignKey("CodigoArticulo")] // Apunta a la propiedad de C#
        public virtual Articulo Articulo { get; set; }
    }
}