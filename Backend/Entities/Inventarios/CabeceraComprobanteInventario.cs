using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Inventarios
{
    [Table("CabeceraComprobanteInventario")]
    public class CabeceraComprobanteInventario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("numero_comprobante")]
        public int NumeroComprobante { get; set; }

        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Column("tipo_movimiento")]
        public int TipoMovimiento { get; set; }

        [StringLength(255)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [Column("total_comprobante", TypeName = "decimal(12, 2)")]
        public decimal TotalComprobante { get; set; }

        public bool Estado { get; set; } = true;

        [ForeignKey("TipoMovimiento")]
        public virtual TipoMovimientoInventario TipoMovimientoInventario { get; set; }

        public virtual ICollection<DetalleComprobanteInventario> Detalles { get; set; } = new List<DetalleComprobanteInventario>();
    }
}
