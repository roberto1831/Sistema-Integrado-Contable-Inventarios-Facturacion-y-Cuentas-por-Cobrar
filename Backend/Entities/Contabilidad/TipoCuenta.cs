using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Contabilidad
{
    [Table("TipoCuenta")]
    public class TipoCuenta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int codigo_tipo { get; set; }

        [Required]
        [StringLength(50)]
        public string nombre { get; set; }

        // El campo 'naturaleza' indica la naturaleza de la cuenta contable.
        // 'D' = Deudora
        // 'C' = Acreedora (Crédito)

        [Required]
        [StringLength(1)]
        public char naturaleza { get; set; } 

        public int nivel { get; set; } = 1;

        public bool estado { get; set; } = true;

        // Navigation Property
        public virtual ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
    }
}
