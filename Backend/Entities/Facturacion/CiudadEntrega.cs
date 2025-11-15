using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Facturacion
{
    [Table("CiudadEntrega")]
    public class CiudadEntrega
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int codigo_ciudad { get; set; }

        [Required]
        [StringLength(50)]
        public string nombre { get; set; }

        public bool estado { get; set; } = true;

        public virtual ICollection<CabeceraFactura> Facturas { get; set; } = new List<CabeceraFactura>();
    }
}
