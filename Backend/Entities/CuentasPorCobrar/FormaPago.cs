using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.CuentasPorCobrar
{
    [Table("FormaPago")]
    public class FormaPago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int codigo_forma { get; set; }

        [Required]
        [StringLength(50)]
        public string nombre { get; set; }

        public bool requiere_referencia { get; set; }

        public bool estado { get; set; } = true;

        public virtual ICollection<DetallePago> Pagos { get; set; } = new List<DetallePago>();
    }
}
