using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Inventarios
{
    // Define el nombre de la tabla en la base de datos
    [Table("Articulos")]
    public class Articulo
    {
        // Define la clave primaria
        [Key]
        // Indica que es una columna de identidad (autoincremental)
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codigo_articulo")]
        public int CodigoArticulo { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Required]
        [Column("precio", TypeName = "decimal(10, 2)")]
        public decimal Precio { get; set; }

        [Column("saldo_actual", TypeName = "decimal(10, 2)")]
        public decimal SaldoActual { get; set; }

        [Column("estado")]
        public bool Estado { get; set; }

        [Column("fecha_creacion")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime FechaCreacion { get; set; }
    }
}
