using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Contabilidad
{
    [Table("CabeceraComprobanteContable")]
    public class CabeceraComprobanteContable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int numero_comprobante { get; set; }

        public DateTime fecha { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string? observaciones { get; set; }

        [Column(TypeName = "decimal(15, 2)")]
        public decimal total_debe { get; set; }

        [Column(TypeName = "decimal(15, 2)")]
        public decimal total_haber { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int cuadrado { get; set; }

        [StringLength(50)]
        public string? origen { get; set; }

        public int? numero_documento_origen { get; set; }

        public bool estado { get; set; } = true;

        // Navigation Property
        public virtual ICollection<DetalleComprobanteContable> Detalles { get; set; } = new List<DetalleComprobanteContable>();
    }
}
