using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace Backend.DTO.Facturacion
{
    public class ClienteDTO
    {
        [Required(ErrorMessage = "El RUC es obligatorio")]
        [StringLength(20, ErrorMessage = "El RUC no puede exceder 20 caracteres")]
        public string Ruc { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string Direccion { get; set; }

        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
    }

    public class ClienteCreateDTO
    {
        [Required(ErrorMessage = "El RUC es obligatorio")]
        [StringLength(20, ErrorMessage = "El RUC no puede exceder 20 caracteres")]
        public string Ruc { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string Direccion { get; set; }

        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        public bool Estado { get; set; } = true;
    }

    public class ClienteUpdateDTO
    {
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string Direccion { get; set; }

        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        public bool? Estado { get; set; }
    }

    public class CiudadEntregaDTO
    {
        public int CodigoCiudad { get; set; }

        [Required(ErrorMessage = "El nombre de la ciudad es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        public bool Estado { get; set; } = true;
    }

    public class CiudadEntregaCreateDTO
    {
        [Required(ErrorMessage = "El nombre de la ciudad es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; }

        public bool Estado { get; set; } = true;
    }

    public class CiudadEntregaUpdateDTO
    {
        public string? Nombre { get; set; }
    }
    public class CabeceraFacturaDTO
    {
        public int NumeroFactura { get; set; }
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El RUC del cliente es obligatorio")]
        [StringLength(20, ErrorMessage = "El RUC no puede exceder 20 caracteres")]
        public string RucCliente { get; set; }

        [Required(ErrorMessage = "El código de ciudad es obligatorio")]
        public int CodigoCiudad { get; set; }

        public decimal Subtotal { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public string NombreCliente { get; set; }
        public string NombreCiudad { get; set; }
        public List<DetalleFacturaDTO> Detalles { get; set; }
    }

    public class CabeceraFacturaCreateDTO
    {
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El RUC del cliente es obligatorio")]
        [StringLength(20, ErrorMessage = "El RUC no puede exceder 20 caracteres")]
        public string RucCliente { get; set; }

        [Required(ErrorMessage = "El código de ciudad es obligatorio")]
        public int CodigoCiudad { get; set; }

        public decimal Subtotal { get; set; } = 0;
        public decimal Iva { get; set; } = 0;
        public decimal Total { get; set; } = 0;
        public bool Estado { get; set; } = true;

        public List<DetalleFacturaCreateDTO> Detalles { get; set; }
    }

    public class DetalleFacturaDTO
    {
        public int IdDetalle { get; set; }
        public int NumeroFactura { get; set; }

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

    public class DetalleFacturaCreateDTO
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

    /// <summary>
    /// DTO genérico para solicitudes de reportes que usan un rango de fechas.
    /// </summary>
    public class ReporteFRequestDTO
    {
        [Required]
        public DateTime FechaInicio { get; set; }
        [Required]
        public DateTime FechaFin { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta del reporte de ventas por ciudad.
    /// </summary>
    public class VentasPorCiudadDTO
    {
        public string NombreCiudad { get; set; }
        public decimal TotalVendido { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta plana del reporte de ventas cruzado por cliente y artículo.
    /// </summary>
    public class VentasClienteArticuloDTO
    {
        public string NombreCliente { get; set; }
        public string NombreArticulo { get; set; }
        public decimal TotalVendido { get; set; }
    }
}
