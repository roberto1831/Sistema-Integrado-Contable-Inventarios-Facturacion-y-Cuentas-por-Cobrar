using System.ComponentModel.DataAnnotations;

namespace Backend.DTO.Contabilidad
{
    public class TipoCuentaDTO
    {
        public int CodigoTipo { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de cuenta es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La naturaleza es obligatoria")]
        [RegularExpression("^[DC]$", ErrorMessage = "La naturaleza debe ser D o C")]
        public char Naturaleza { get; set; }

        public int Nivel { get; set; } = 1;
        public bool Estado { get; set; } = true;
    }

    public class TipoCuentaCreateDTO
    {
        [Required(ErrorMessage = "El nombre del tipo de cuenta es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La naturaleza es obligatoria")]
        [RegularExpression("^[DC]$", ErrorMessage = "La naturaleza debe ser D o C")]
        public char Naturaleza { get; set; }

        public int Nivel { get; set; } = 1;
        public bool Estado { get; set; } = true;
    }

    public class CuentaDTO
    {
        [Required(ErrorMessage = "El código de cuenta es obligatorio")]
        [StringLength(20, ErrorMessage = "El código no puede exceder 20 caracteres")]
        public string CodigoCuenta { get; set; }

        [Required(ErrorMessage = "El nombre de la cuenta es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El código de tipo es obligatorio")]
        public int CodigoTipo { get; set; }

        public int Nivel { get; set; } = 1;

        [StringLength(20, ErrorMessage = "El código de cuenta padre no puede exceder 20 caracteres")]
        public string CuentaPadre { get; set; }

        public bool AceptaMovimiento { get; set; } = true;
        public decimal SaldoActual { get; set; }
        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public string NombreTipoCuenta { get; set; }
        public string NombreCuentaPadre { get; set; }
    }

    public class CuentaCreateDTO
    {
        [Required(ErrorMessage = "El código de cuenta es obligatorio")]
        [StringLength(20, ErrorMessage = "El código no puede exceder 20 caracteres")]
        public string CodigoCuenta { get; set; }

        [Required(ErrorMessage = "El nombre de la cuenta es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El código de tipo es obligatorio")]
        public int CodigoTipo { get; set; }

        public int Nivel { get; set; } = 1;

        [StringLength(20, ErrorMessage = "El código de cuenta padre no puede exceder 20 caracteres")]
        public string CuentaPadre { get; set; }

        public bool AceptaMovimiento { get; set; } = true;
        public decimal SaldoActual { get; set; } = 0;
        public bool Estado { get; set; } = true;
    }

    public class CuentaUpdateDTO
    {
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        public int? CodigoTipo { get; set; }
        public int? Nivel { get; set; }

        [StringLength(20, ErrorMessage = "El código de cuenta padre no puede exceder 20 caracteres")]
        public string CuentaPadre { get; set; }

        public bool? AceptaMovimiento { get; set; }
        public decimal? SaldoActual { get; set; }
        public bool? Estado { get; set; }
    }

    public class CabeceraComprobanteContableDTO
    {
        public int NumeroComprobante { get; set; }
        public DateTime Fecha { get; set; }

        [StringLength(255, ErrorMessage = "Las observaciones no pueden exceder 255 caracteres")]
        public string Observaciones { get; set; }

        public decimal TotalDebe { get; set; }
        public decimal TotalHaber { get; set; } = 0;

        [StringLength(50, ErrorMessage = "El origen no puede exceder 50 caracteres")]
        public string Origen { get; set; }

        public int? NumeroDocumentoOrigen { get; set; }
        public bool Estado { get; set; } = true;

        public List<DetalleComprobanteContableCreateDTO> Detalles { get; set; }
    }

    public class DetalleComprobanteContableDTO
    {
        public int IdDetalle { get; set; }
        public int NumeroComprobante { get; set; }

        [Required(ErrorMessage = "El código de cuenta es obligatorio")]
        [StringLength(20, ErrorMessage = "El código no puede exceder 20 caracteres")]
        public string CodigoCuenta { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El debe debe ser mayor o igual a 0")]
        public decimal Debe { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "El haber debe ser mayor o igual a 0")]
        public decimal Haber { get; set; } = 0;

        [StringLength(255, ErrorMessage = "La descripción no puede exceder 255 caracteres")]
        public string Descripcion { get; set; }

        // Propiedades de navegación
        public string NombreCuenta { get; set; }
    }

    public class DetalleComprobanteContableCreateDTO
    {
        [Required(ErrorMessage = "El código de cuenta es obligatorio")]
        [StringLength(20, ErrorMessage = "El código no puede exceder 20 caracteres")]
        public string CodigoCuenta { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El debe debe ser mayor o igual a 0")]
        public decimal Debe { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "El haber debe ser mayor o igual a 0")]
        public decimal Haber { get; set; } = 0;

        [StringLength(255, ErrorMessage = "La descripción no puede exceder 255 caracteres")]
        public string Descripcion { get; set; }
    }

    // DTO para un detalle al crear un comprobante
    public class DetalleComprobanteCreateDTO
    {
        [Required]
        public string CodigoCuenta { get; set; }
        public decimal Debe { get; set; } = 0;
        public decimal Haber { get; set; } = 0;
        public string Descripcion { get; set; }
    }

    // DTO para crear la cabecera con sus detalles
    public class ComprobanteContableCreateDTO
    {
        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Observaciones { get; set; }

        [MinLength(2, ErrorMessage = "Debe haber al menos dos detalles para un asiento contable.")]
        public List<DetalleComprobanteCreateDTO> Detalles { get; set; }
    }

    // DTO para mostrar un detalle completo
    public class DetalleComprobanteDTO
    {
        public int IdDetalle { get; set; }
        public string CodigoCuenta { get; set; }
        public string NombreCuenta { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public string Descripcion { get; set; }
    }

    // DTO para mostrar una cabecera con sus detalles
    public class ComprobanteContableDTO
    {
        public int NumeroComprobante { get; set; }
        public DateTime Fecha { get; set; }
        public string Observaciones { get; set; }
        public decimal TotalDebe { get; set; }
        public decimal TotalHaber { get; set; }
        public int Cuadrado { get; set; }
        public string Origen { get; set; }
        public List<DetalleComprobanteDTO> Detalles { get; set; }
    }
}
