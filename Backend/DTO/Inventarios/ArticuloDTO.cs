using System.ComponentModel.DataAnnotations;

namespace Backend.DTO.Inventarios
{
    public class ArticuloDTO
    {
        public int CodigoArticulo { get; set; }

        [Required(ErrorMessage = "El nombre del artículo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        public decimal SaldoActual { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
    }

    public class ArticuloCreateDTO
    {
        [Required(ErrorMessage = "El nombre del artículo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        public decimal SaldoActual { get; set; } = 0;
        public bool Estado { get; set; } = true;
    }

    public class ArticuloUpdateDTO
    {
        public int CodigoArticulo { get; set; }

        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string? Nombre { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal? Precio { get; set; }

        public decimal? SaldoActual { get; set; }
        public bool? Estado { get; set; }
    }

    public class TipoMovimientoInventarioDTO
    {
        public int CodigoTipo { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de movimiento es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El signo es obligatorio")]
        [Range(-1, 1, ErrorMessage = "El signo debe ser -1 o 1")]
        public int Signo { get; set; }

        public bool Estado { get; set; } = true;
    }

    public class TipoMovimientoInventarioCreateDTO
    {
        [Required(ErrorMessage = "El nombre del tipo de movimiento es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El signo es obligatorio")]
        [Range(-1, 1, ErrorMessage = "El signo debe ser -1 o 1")]
        public int Signo { get; set; }

        public bool Estado { get; set; } = true;
    }

    public class CabeceraComprobanteInventarioDTO
    {
        public int NumeroComprobante { get; set; }
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El tipo de movimiento es obligatorio")]
        public int TipoMovimiento { get; set; }

        [StringLength(255, ErrorMessage = "Las observaciones no pueden exceder 255 caracteres")]
        public string Observaciones { get; set; }

        public decimal TotalComprobante { get; set; }
        public bool Estado { get; set; } = true;

        // Propiedad de navegación
        public string NombreTipoMovimiento { get; set; }
        public List<DetalleComprobanteInventarioDTO> Detalles { get; set; }
    }

    public class CabeceraComprobanteInventarioCreateDTO
    {
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El tipo de movimiento es obligatorio")]
        public int TipoMovimiento { get; set; }

        [StringLength(255, ErrorMessage = "Las observaciones no pueden exceder 255 caracteres")]
        public string Observaciones { get; set; }

        public decimal TotalComprobante { get; set; } = 0;
        public bool Estado { get; set; } = true;

        public List<DetalleComprobanteInventarioCreateDTO> Detalles { get; set; }
    }

    public class DetalleComprobanteInventarioDTO
    {
        public int IdDetalle { get; set; }
        public int NumeroComprobante { get; set; }

        [Required(ErrorMessage = "El código del artículo es obligatorio")]
        public int CodigoArticulo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public decimal Cantidad { get; set; }

        [Required(ErrorMessage = "El precio unitario es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor a 0")]
        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }

        // Propiedades de navegación
        public string NombreArticulo { get; set; }
    }

    public class DetalleComprobanteInventarioCreateDTO
    {
        [Required(ErrorMessage = "El código del artículo es obligatorio")]
        public int CodigoArticulo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public decimal Cantidad { get; set; }

        [Required(ErrorMessage = "El precio unitario es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor a 0")]
        public decimal PrecioUnitario { get; set; }
    }

    // Para mostrar artículos en listas o al obtener uno
    public class ArticuloViewDTO
    {
        public int CodigoArticulo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public decimal SaldoActual { get; set; }
    }

    public class DetalleComprobanteCreateDTO
    {
        [Required]
        public int CodigoArticulo { get; set; }
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Cantidad { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal PrecioUnitario { get; set; }
    }

    public class ComprobanteInventarioCreateDTO
    {
        [Required]
        public int TipoMovimiento { get; set; }
        [StringLength(255)]
        public string? Observaciones { get; set; }
        [Required]
        [MinLength(1)]
        public List<DetalleComprobanteCreateDTO> Detalles { get; set; }
    }

    // --- DTOs para MOSTRAR un comprobante ---
    public class DetalleComprobanteViewDTO
    {
        public int IdDetalle { get; set; }
        public int CodigoArticulo { get; set; }
        public string NombreArticulo { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class ComprobanteInventarioViewDTO
    {
        public int NumeroComprobante { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreTipoMovimiento { get; set; }
        public string Observaciones { get; set; }
        public decimal TotalComprobante { get; set; }
        public bool Anulado { get; set; }
        public List<DetalleComprobanteViewDTO> Detalles { get; set; }
    }

    // Para el Reporte 2: Asiento de compra
    public class AsientoCompraDTO
    {
        public int NumeroComprobante { get; set; }
        public DateTime Fecha { get; set; }
        public string Concepto { get; set; }
        public decimal Total { get; set; } // Representa tanto el Debe como el Haber
    }

    /// <summary>
    /// DTO para la solicitud del reporte de saldos a una fecha específica.
    /// </summary>
    public class ReporteSaldosRequestDTO
    {
        [Required]
        public DateTime FechaCorte { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta del reporte de saldos.
    /// </summary>
    public class SaldoArticuloDTO
    {
        public string NombreArticulo { get; set; }
        public decimal SaldoCalculado { get; set; }
    }

    /// <summary>
    /// DTO para la solicitud del reporte de movimientos con rango de fechas.
    /// </summary>
    public class ReporteMovimientosRequestDTO
    {
        [Required]
        public DateTime FechaInicio { get; set; }
        [Required]
        public DateTime FechaFin { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta plana que se enviará al frontend.
    /// </summary>
    public class MovimientoCruzadoDTO
    {
        public string NombreArticulo { get; set; }
        public string NombreTipoMovimiento { get; set; }
        public decimal TotalCantidad { get; set; }
    }

}
