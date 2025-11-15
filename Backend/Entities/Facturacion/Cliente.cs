using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Entities.CuentasPorCobrar;

namespace Backend.Entities.Facturacion
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        [StringLength(20)]
        public string ruc { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre { get; set; }

        [StringLength(200)]
        public string? direccion { get; set; }

        [StringLength(20)]
        public string? telefono { get; set; }

        [StringLength(100)]
        public string? email { get; set; }

        public bool estado { get; set; } = true;

        public DateTime fecha_creacion { get; set; } = DateTime.Now;

        public virtual ICollection<CabeceraFactura> Facturas { get; set; } = new List<CabeceraFactura>();
        public virtual ICollection<CabeceraCuentasPorCobrar> CuentasPorCobrar { get; set; } = new List<CabeceraCuentasPorCobrar>();
    }
}
