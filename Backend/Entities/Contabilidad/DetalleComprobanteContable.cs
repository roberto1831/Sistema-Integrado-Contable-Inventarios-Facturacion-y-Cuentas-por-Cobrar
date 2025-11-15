using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Contabilidad
{
    [Table("DetalleComprobanteContable")]
    public class DetalleComprobanteContable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_detalle { get; set; }

        [Required]
        public int numero_comprobante { get; set; }

        [Required]
        [StringLength(20)]
        public string codigo_cuenta { get; set; }

        [Column(TypeName = "decimal(15, 2)")]
        public decimal debe { get; set; }

        [Column(TypeName = "decimal(15, 2)")]
        public decimal haber { get; set; }

        [StringLength(255)]
        public string? descripcion { get; set; }

        // Navigation Properties
        [ForeignKey("numero_comprobante")]
        public virtual CabeceraComprobanteContable CabeceraComprobanteContable { get; set; }

        [ForeignKey("codigo_cuenta")]
        public virtual Cuenta Cuenta { get; set; }
    }
}
