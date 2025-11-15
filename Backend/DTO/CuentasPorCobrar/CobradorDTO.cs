using System.ComponentModel.DataAnnotations;

namespace Backend.DTO.CuentasPorCobrar
{
    public class CobradorDTO
    {
        [Required(ErrorMessage = "La cédula es obligatoria")]
        [StringLength(20, ErrorMessage = "La cédula no puede exceder 20 caracteres")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string Direccion { get; set; }

        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje de comisión debe estar entre 0 y 100")]
        public decimal ComisionPorcentaje { get; set; }

        public bool Estado { get; set; } = true;
        public DateTime FechaIngreso { get; set; }
    }

    public class CobradorCreateDTO
    {
        [Required(ErrorMessage = "La cédula es obligatoria")]
        [StringLength(20, ErrorMessage = "La cédula no puede exceder 20 caracteres")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string Direccion { get; set; }

        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje de comisión debe estar entre 0 y 100")]
        public decimal ComisionPorcentaje { get; set; } = 0;

        public bool Estado { get; set; } = true;
        public DateTime FechaIngreso { get; set; } = DateTime.Now;
    }

    public class CobradorUpdateDTO
    {
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string Direccion { get; set; }

        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje de comisión debe estar entre 0 y 100")]
        public decimal? ComisionPorcentaje { get; set; }

        public bool? Estado { get; set; }
    }

    public class FormaPagoDTO
    {
        public int CodigoForma { get; set; }

        [Required(ErrorMessage = "El nombre de la forma de pago es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        public bool RequiereReferencia { get; set; }
        public bool Estado { get; set; } = true;
    }

    public class FormaPagoCreateDTO
    {
        [Required(ErrorMessage = "El nombre de la forma de pago es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        public bool RequiereReferencia { get; set; } = false;
        public bool Estado { get; set; } = true;
    }

    public class CabeceraCuentasPorCobrarDTO
    {
        public int IdCuenta { get; set; }

        [Required(ErrorMessage = "El número de factura es obligatorio")]
        public int NumeroFactura { get; set; }

        public DateTime FechaFactura { get; set; }

        [Required(ErrorMessage = "El valor de la factura es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0")]
        public decimal ValorFactura { get; set; }

        [Required(ErrorMessage = "El RUC del cliente es obligatorio")]
        [StringLength(20, ErrorMessage = "El RUC no puede exceder 20 caracteres")]
        public string RucCliente { get; set; }

        [Required(ErrorMessage = "El saldo pendiente es obligatorio")]
        public decimal SaldoPendiente { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede exceder 20 caracteres")]
        public string Estado { get; set; } = "PENDIENTE";

        // Propiedades de navegación
        public string NombreCliente { get; set; }
        public List<DetallePagoDTO> Pagos { get; set; }
    }

    public class CabeceraCuentasPorCobrarCreateDTO
    {
        [Required(ErrorMessage = "El número de factura es obligatorio")]
        public int NumeroFactura { get; set; }

        public DateTime FechaFactura { get; set; }

        [Required(ErrorMessage = "El valor de la factura es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0")]
        public decimal ValorFactura { get; set; }

        [Required(ErrorMessage = "El RUC del cliente es obligatorio")]
        [StringLength(20, ErrorMessage = "El RUC no puede exceder 20 caracteres")]
        public string RucCliente { get; set; }

        [Required(ErrorMessage = "El saldo pendiente es obligatorio")]
        public decimal SaldoPendiente { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede exceder 20 caracteres")]
        public string Estado { get; set; } = "PENDIENTE";
    }

    public class DetallePagoDTO
    {
        public int IdPago { get; set; }
        public int IdCuenta { get; set; }
        public DateTime FechaPago { get; set; }

        [Required(ErrorMessage = "El código de forma de pago es obligatorio")]
        public int CodigoForma { get; set; }

        [Required(ErrorMessage = "El valor del pago es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0")]
        public decimal ValorPago { get; set; }

        [Required(ErrorMessage = "La cédula del cobrador es obligatoria")]
        [StringLength(20, ErrorMessage = "La cédula no puede exceder 20 caracteres")]
        public string CedulaCobrador { get; set; }

        [StringLength(100, ErrorMessage = "La referencia no puede exceder 100 caracteres")]
        public string Referencia { get; set; }

        [StringLength(255, ErrorMessage = "Las observaciones no pueden exceder 255 caracteres")]
        public string Observaciones { get; set; }

        // Propiedades de navegación
        public string NombreFormaPago { get; set; }
        public string NombreCobrador { get; set; }
    }

    public class DetallePagoCreateDTO
    {
        [Required(ErrorMessage = "El ID de cuenta es obligatorio")]
        public int IdCuenta { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El código de forma de pago es obligatorio")]
        public int CodigoForma { get; set; }

        [Required(ErrorMessage = "El valor del pago es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0")]
        public decimal ValorPago { get; set; }

        [Required(ErrorMessage = "La cédula del cobrador es obligatoria")]
        [StringLength(20, ErrorMessage = "La cédula no puede exceder 20 caracteres")]
        public string CedulaCobrador { get; set; }

        [StringLength(100, ErrorMessage = "La referencia no puede exceder 100 caracteres")]
        public string? Referencia { get; set; }

        [StringLength(255, ErrorMessage = "Las observaciones no pueden exceder 255 caracteres")]
        public string? Observaciones { get; set; }
    }

    public class PagoCreateDTO
    {
        [Required]
        public int NumeroFactura { get; set; }

        [Required]
        public decimal ValorPago { get; set; }

        [Required]
        public int CodigoFormaPago { get; set; }

        [Required]
        public string CedulaCobrador { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.Now;
    }

    public class ReporteCxCRequestDTO
    {
        [Required]
        public DateTime FechaInicio { get; set; }
        [Required]
        public DateTime FechaFin { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta del reporte de estado de cuenta.
    /// </summary>
    public class EstadoCuentaDTO
    {
        public int NumeroFactura { get; set; }
        public string Cliente { get; set; }
        public decimal ValorFactura { get; set; }
        public decimal SaldoPorCobrar { get; set; }
    }

    public class RecaudacionPorCobradorDTO
    {
        public string Cobrador { get; set; }
        public string FormaDePago { get; set; }
        public decimal ValorRecaudado { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta plana del reporte de recaudación.
    /// </summary>
    public class RecaudadoPorCobradorDTO
    {
        public string Cobrador { get; set; }
        public string FormaDePago { get; set; }
        public decimal ValorRecaudado { get; set; }
    }
}
