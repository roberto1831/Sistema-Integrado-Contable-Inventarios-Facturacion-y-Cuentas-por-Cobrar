using Backend.Context;
using Backend.DTO.Facturacion;
using Backend.Entities.Facturacion;
using Backend.Entities.Contabilidad; // Para el asiento automático
using Backend.Entities.Inventarios;  // Para validar y rebajar saldo
using Backend.Entities.CuentasPorCobrar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;
using Backend.DTO.Comun;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturacionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public FacturacionController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // =============================================
        // FORMULARIO SIMPLE: CLIENTE
        // =============================================

        [HttpGet("clientes")]
        public async Task<IActionResult> GetClientes()
        {
            var clientes = await _context.Clientes
                .Where(c => c.estado == true)
                .Select(c => new ClienteDTO
                {
                    Ruc = c.ruc,
                    Nombre = c.nombre,
                    Direccion = c.direccion,
                    Telefono = c.telefono,
                    Email = c.email,
                    FechaCreacion = c.fecha_creacion
                }).ToListAsync();
            return Ok(clientes);
        }

        [HttpPost("clientes")]
        public async Task<IActionResult> CreateCliente([FromBody] ClienteCreateDTO clienteDto)
        {
            if (await _context.Clientes.AnyAsync(c => c.ruc == clienteDto.Ruc))
            {
                return BadRequest("Ya existe un cliente con el mismo RUC.");
            }
            var cliente = new Cliente
            {
                ruc = clienteDto.Ruc,
                nombre = clienteDto.Nombre,
                direccion = clienteDto.Direccion,
                telefono = clienteDto.Telefono,
                email = clienteDto.Email
            };
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCliente), new { ruc = cliente.ruc }, cliente);
        }

        [HttpGet("clientes/{ruc}")]
        public async Task<IActionResult> GetCliente(string ruc)
        {
            var cliente = await _context.Clientes.FindAsync(ruc);
            if (cliente == null || !cliente.estado) return NotFound();
            return Ok(new ClienteDTO
            {
                Ruc = cliente.ruc,
                Nombre = cliente.nombre,
                Direccion = cliente.direccion,
                Telefono = cliente.telefono,
                Email = cliente.email
            });
        }

        [HttpPut("clientes/{ruc}")]
        public async Task<IActionResult> UpdateCliente(string ruc, [FromBody] ClienteUpdateDTO clienteDto)
        {
            var cliente = await _context.Clientes.FindAsync(ruc);
            if (cliente == null) return NotFound();

            cliente.nombre = clienteDto.Nombre ?? cliente.nombre;
            cliente.direccion = clienteDto.Direccion ?? cliente.direccion;
            cliente.telefono = clienteDto.Telefono ?? cliente.telefono;
            cliente.email = clienteDto.Email ?? cliente.email;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("clientes/{ruc}")]
        public async Task<IActionResult> DeleteCliente(string ruc)
        {
            var cliente = await _context.Clientes.FindAsync(ruc);
            if (cliente == null) return NotFound();
            cliente.estado = false; // Borrado lógico
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // =============================================
        // FORMULARIO SIMPLE: CIUDAD DE ENTREGA
        // =============================================

        [HttpGet("ciudades")]
        public async Task<IActionResult> GetCiudades()
        {
            return Ok(await _context.CiudadEntrega.Where(c => c.estado).ToListAsync());
        }

        [HttpPost("ciudades")]
        public async Task<IActionResult> CreateCiudad([FromBody] CiudadEntregaCreateDTO ciudadDto)
        {
            var ciudad = new CiudadEntrega
            {
                nombre = ciudadDto.Nombre
            };
            _context.CiudadEntrega.Add(ciudad);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCiudad), new { id = ciudad.codigo_ciudad }, ciudad);
        }

        [HttpGet("ciudades/{id}")]
        public async Task<IActionResult> GetCiudad(int id)
        {
            var ciudad = await _context.CiudadEntrega.FindAsync(id);
            if (ciudad == null || !ciudad.estado) return NotFound();
            return Ok(ciudad);
        }

        [HttpPut("ciudades/{id}")]
        public async Task<IActionResult> UpdateCiudad(int id, [FromBody] CiudadEntregaUpdateDTO ciudadDto)
        {
            var ciudad = await _context.CiudadEntrega.FindAsync(id);
            if (ciudad == null || !ciudad.estado)
            {
                return NotFound($"No se encontró la ciudad con ID {id}.");
            }

            ciudad.nombre = ciudadDto.Nombre ?? ciudad.nombre;
            // Aquí podrías actualizar otros campos si los tuvieras

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // --- MÉTODO [HttpDelete] AÑADIDO ---
        [HttpDelete("ciudades/{id}")]
        public async Task<IActionResult> DeleteCiudad(int id)
        {
            var ciudad = await _context.CiudadEntrega.FindAsync(id);
            if (ciudad == null)
            {
                return NotFound($"No se encontró la ciudad con ID {id}.");
            }

            ciudad.estado = false; // Borrado lógico, igual que en Clientes
            await _context.SaveChangesAsync();
            return NoContent();
        }


        // =============================================
        // FORMULARIO COMPLEJO: FACTURA
        // =============================================
    

        [HttpPost("facturas")]
        public async Task<IActionResult> CreateFactura([FromBody] CabeceraFacturaCreateDTO facturaDto)
        {
            if (!ModelState.IsValid || facturaDto.Detalles == null || !facturaDto.Detalles.Any())
            {
                return BadRequest(new { message = "Datos de factura inválidos o sin detalle." });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Crear Cabecera de Factura
                var cabecera = new CabeceraFactura
                {
                    ruc_cliente = facturaDto.RucCliente,
                    codigo_ciudad = facturaDto.CodigoCiudad,
                    fecha = facturaDto.Fecha,
                    subtotal = facturaDto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario),
                    iva = facturaDto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario) * 0.12m, // Asumiendo IVA 12%
                };
                cabecera.total = cabecera.subtotal + cabecera.iva;
                _context.CabeceraFactura.Add(cabecera);
                await _context.SaveChangesAsync();

                // 2. Procesar Detalles y Rebajar Inventario
                foreach (var detalleDto in facturaDto.Detalles)
                {
                    var articulo = await _context.Articulos.FindAsync(detalleDto.CodigoArticulo);
                    if (articulo == null || articulo.SaldoActual < detalleDto.Cantidad)
                    {
                        throw new Exception($"Stock insuficiente para el artículo '{articulo?.Nombre ?? "Desconocido"}'.");
                    }
                    articulo.SaldoActual -= detalleDto.Cantidad;

                    var detalleFactura = new DetalleFactura
                    {
                        numero_factura = cabecera.numero_factura,
                        codigo_articulo = detalleDto.CodigoArticulo,
                        cantidad = detalleDto.Cantidad,
                        precio_unitario = detalleDto.PrecioUnitario
                    };
                    _context.DetalleFactura.Add(detalleFactura);
                }

                // 3. Crear Cuenta por Cobrar (Lógica del trigger tr_CrearCuentaPorCobrar)
                var cuentaPorCobrar = new CabeceraCuentasPorCobrar
                {
                    numero_factura = cabecera.numero_factura,
                    fecha_factura = cabecera.fecha,
                    valor_factura = cabecera.total,
                    ruc_cliente = cabecera.ruc_cliente,
                    saldo_pendiente = cabecera.total,
                    estado = "PENDIENTE"
                };
                _context.CabeceraCuentasPorCobrar.Add(cuentaPorCobrar);

                // 4. Generar Asiento Contable (Lógica del trigger tr_AsientoContableFacturacion)
                var cuentaCxC = _configuration["CuentasContablesFacturacion:CuentasPorCobrar"];
                var cuentaVentas = _configuration["CuentasContablesFacturacion:Ventas"];
                var cuentaIva = _configuration["CuentasContablesFacturacion:IVAPorPagar"];

                var cabeceraContable = new CabeceraComprobanteContable
                {
                    fecha = cabecera.fecha,
                    observaciones = $"Asiento por venta, Factura #{cabecera.numero_factura}",
                    total_debe = cabecera.total,
                    total_haber = cabecera.total,
                    origen = "FACTURACION",
                    numero_documento_origen = cabecera.numero_factura
                };
                _context.CabeceraComprobanteContable.Add(cabeceraContable);
                await _context.SaveChangesAsync();

                // Detalle DEBE (Cuentas por Cobrar)
                _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaCxC, debe = cabecera.total, haber = 0 });
                // Detalle HABER (Ventas)
                _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaVentas, debe = 0, haber = cabecera.subtotal });
                // Detalle HABER (IVA por Pagar)
                _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaIva, debe = 0, haber = cabecera.iva });

                // 5. Guardar todos los cambios y confirmar la transacción
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = $"Factura N° {cabecera.numero_factura} guardada con éxito.", facturaId = cabecera.numero_factura });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("facturas/{id}")]
        public async Task<IActionResult> GetFactura(int id)
        {
            var factura = await _context.CabeceraFactura
                .Include(f => f.Cliente)
                .Include(f => f.CiudadEntrega)
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Articulo)
                .Where(f => f.numero_factura == id)
                .Select(f => new CabeceraFacturaDTO
                {
                    NumeroFactura = f.numero_factura,
                    Fecha = f.fecha,
                    RucCliente = f.ruc_cliente,
                    NombreCliente = f.Cliente.nombre,
                    CodigoCiudad = f.codigo_ciudad,
                    NombreCiudad = f.CiudadEntrega.nombre,
                    Subtotal = f.subtotal,
                    Iva = f.iva,
                    Total = f.total,
                    Estado = f.estado,
                    Detalles = f.Detalles.Select(d => new DetalleFacturaDTO
                    {
                        IdDetalle = d.id_detalle,
                        CodigoArticulo = d.codigo_articulo,
                        NombreArticulo = d.Articulo.Nombre,
                        Cantidad = d.cantidad,
                        PrecioUnitario = d.precio_unitario,
                        Subtotal = d.subtotal
                    }).ToList()
                }).FirstOrDefaultAsync();

            if (factura == null) return NotFound();
            return Ok(factura);
        }

        // =============================================
        // REPORTES
        // =============================================


        /// <summary>
        /// Obtiene el total de ventas agrupado por ciudad dentro de un rango de fechas.
        /// </summary>
        /// <param name="request">Objeto que contiene la fecha de inicio y fin.</param>
        /// <returns>Una lista de ciudades con su total vendido.</returns>
        [HttpPost("reportes/ventas-por-ciudad")]
        public async Task<IActionResult> GetReporteVentasPorCiudad([FromBody] ReporteFRequestDTO request)
        {
            // Ajustar la fecha de fin para asegurar que se incluya todo el día.
            var fechaFinAjustada = request.FechaFin.Date.AddDays(1).AddTicks(-1);

            var ventasPorCiudad = await _context.CabeceraFactura
                .Where(f => f.estado && f.fecha >= request.FechaInicio && f.fecha <= fechaFinAjustada)
                .Include(f => f.CiudadEntrega)
                .GroupBy(f => new { f.CiudadEntrega.codigo_ciudad, f.CiudadEntrega.nombre })
                .Select(g => new VentasPorCiudadDTO
                {
                    NombreCiudad = g.Key.nombre,
                    TotalVendido = g.Sum(f => f.total)
                })
                .OrderByDescending(r => r.TotalVendido)
                .ToListAsync();

            return Ok(ventasPorCiudad);
        }

        [HttpGet("reportes/ventas-por-ciudad")]
        public async Task<IActionResult> GetReporteVentasPorCiudad([FromQuery] DateTime fechaDesde, [FromQuery] DateTime fechaHasta)
        {
            var ventasPorCiudad = await _context.CabeceraFactura
                .Where(f => f.estado && f.fecha >= fechaDesde && f.fecha <= fechaHasta)
                .Include(f => f.CiudadEntrega)
                .GroupBy(f => new { f.CiudadEntrega.nombre })
                .Select(g => new
                {
                    Ciudad = g.Key.nombre,
                    TotalVendido = g.Sum(f => f.total)
                })
                .OrderByDescending(r => r.TotalVendido)
                .ToListAsync();

            return Ok(ventasPorCiudad);
        }

      
        [HttpPost("reportes/ventas-cliente-articulo")]
        public async Task<IActionResult> GetReporteVentasClienteArticulo([FromBody] ReporteRequestDTO request)
        {
            var fechaFinAjustada = request.FechaFin.Date.AddDays(1).AddTicks(-1);

            var ventasCruzadas = await _context.DetalleFactura
                .Where(d => d.CabeceraFactura.estado &&
                              d.CabeceraFactura.fecha >= request.FechaInicio &&
                              d.CabeceraFactura.fecha <= fechaFinAjustada)
                .Include(d => d.Articulo)
                .Include(d => d.CabeceraFactura.Cliente)
                .GroupBy(d => new {
                    ClienteNombre = d.CabeceraFactura.Cliente.nombre,
                    ArticuloNombre = d.Articulo.Nombre
                })
                .Select(g => new VentasClienteArticuloDTO
                {
                    NombreCliente = g.Key.ClienteNombre,
                    NombreArticulo = g.Key.ArticuloNombre,
                    TotalVendido = g.Sum(d => d.subtotal) 
                })
                .Where(r => r.TotalVendido > 0)
                .OrderBy(r => r.NombreArticulo)
                .ThenBy(r => r.NombreCliente)
                .ToListAsync();

            return Ok(ventasCruzadas);
        }
    }
}
