using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities.Comun
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(50)]
        [Column("nombre_usuario")]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(255)]
        [Column("contrasena")]
        public string Contrasena { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nombre_completo")]
        public string NombreCompleto { get; set; }

        [Column("estado")]
        public bool Estado { get; set; } = true;

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
