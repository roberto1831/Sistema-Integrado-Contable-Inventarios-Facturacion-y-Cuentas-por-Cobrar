using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Contabilidad
{
    [Table("Cuentas")]
    public class Cuenta
    {
        [Key]
        [StringLength(20)]
        public string codigo_cuenta { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre { get; set; }

        [Required]
        public int codigo_tipo { get; set; }

        public int nivel { get; set; } = 1;

        [StringLength(20)]
        public string? cuenta_padre { get; set; }

        public bool acepta_movimiento { get; set; } = true;

        [Column(TypeName = "decimal(15, 2)")]
        public decimal saldo_actual { get; set; }

        public bool estado { get; set; } = true;

        // Navigation Properties
        [ForeignKey("codigo_tipo")]
        public virtual TipoCuenta TipoCuenta { get; set; }

        [ForeignKey("cuenta_padre")]
        public virtual Cuenta? CuentaPadre { get; set; }

        public virtual ICollection<Cuenta> SubCuentas { get; set; } = new List<Cuenta>();
    }
}
