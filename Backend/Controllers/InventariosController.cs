using Backend.Context;
using Backend.DTO.Inventarios;
using Backend.Entities.Contabilidad;
using Backend.Entities.Inventarios;
using Microsoft.AspNetCore.Authorization; // ¡Importante para la seguridad!
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Necesario para leer appsettings
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // [Authorize] // Descomenta esta línea cuando implementes la autenticación JWT
    public class InventariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration; // Inyectar configuración

        // Constructor actualizado para recibir IConfiguration
        public InventariosController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // =====================================================
        // ENDPOINTS PARA ARTÍCULOS (CRUD BÁSICO)
        // =====================================================

        [HttpGet("articulos")]
        public async Task<IActionResult> GetArticulos()
        {
            var articulos = await _context.Articulos
                                          .Where(a => a.Estado == true)
                                          .Select(a => new ArticuloDTO
                                          {
                                              CodigoArticulo = a.CodigoArticulo,
                                              Nombre = a.Nombre,
                                              Precio = a.Precio,
                                              SaldoActual = a.SaldoActual,
                                              FechaCreacion = a.FechaCreacion
                                          }).ToListAsync();
            return Ok(articulos);
        }

        [HttpGet("articulos/{id}")]
        public async Task<IActionResult> GetArticulo(int id)
        {
            var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.CodigoArticulo == id && a.Estado == true);
            if (articulo == null)
            {
                return NotFound(new { message = $"No se encontró el artículo con el código {id}." });
            }

            var articuloDto = new ArticuloDTO
            {
                CodigoArticulo = articulo.CodigoArticulo,
                Nombre = articulo.Nombre,
                Precio = articulo.Precio,
                SaldoActual = articulo.SaldoActual,
                FechaCreacion = articulo.FechaCreacion
            };

            return Ok(articuloDto);
        }

        [HttpPost("articulos")]
        public async Task<IActionResult> PostArticulo([FromBody] ArticuloCreateDTO articuloDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nuevoArticulo = new Articulo
            {
                Nombre = articuloDto.Nombre,
                Precio = articuloDto.Precio,
                Estado = articuloDto.Estado,
                // SaldoActual se deja en su valor por defecto (0)
            };

            _context.Articulos.Add(nuevoArticulo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetArticulo), new { id = nuevoArticulo.CodigoArticulo }, nuevoArticulo);
        }

        [HttpPut("articulos/{id}")]
        public async Task<IActionResult> PutArticulo(int id, [FromBody] ArticuloUpdateDTO articuloDto)
        {
            if (id != articuloDto.CodigoArticulo)
            {
                return BadRequest(new { message = "El código del artículo no coincide." });
            }

            var articulo = await _context.Articulos.FindAsync(id);

            if (articulo == null || articulo.Estado == false)
            {
                return NotFound(new { message = $"No se encontró el artículo con el código {id}." });
            }


            articulo.Nombre = articuloDto.Nombre ?? articulo.Nombre;
            articulo.Precio = articuloDto.Precio ?? articulo.Precio;
            articulo.SaldoActual = articuloDto.SaldoActual ?? articulo.SaldoActual;
            articulo.Estado = articuloDto.Estado ?? articulo.Estado;


            _context.Entry(articulo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("articulos/{id}")]
        public async Task<IActionResult> DeleteArticulo(int id)
        {
            var articulo = await _context.Articulos.FindAsync(id);
            if (articulo == null)
            {
                return NotFound(new { message = $"No se encontró el artículo con el código {id}." });
            }

            articulo.Estado = false; // Soft delete
            _context.Entry(articulo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Artículo desactivado correctamente." });
        }

        // =====================================================
        // ENDPOINTS PARA TIPOS DE MOVIMIENTO
        // =====================================================

        [HttpGet("tipos-movimiento")]
        public async Task<IActionResult> GetTiposMovimiento()
        {
            var tipos = await _context.TipoMovimientoInventario
                                    .Where(t => t.Estado == true)
                                    .ToListAsync();
            return Ok(tipos);
        }
        [HttpGet("tipos-movimiento/{id}")]
        public async Task<IActionResult> GetTipoMovimiento(int id)
        {
            var tipoMovimiento = await _context.TipoMovimientoInventario.FindAsync(id);
            if (tipoMovimiento == null || !tipoMovimiento.Estado)
            {
                return NotFound($"No se encontró el tipo de movimiento con ID {id}.");
            }
            return Ok(tipoMovimiento);
        }

        [HttpPost("tipos-movimiento")]
        public async Task<IActionResult> PostTipoMovimiento([FromBody] TipoMovimientoInventarioCreateDTO tipoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nuevoTipo = new TipoMovimientoInventario
            {
                Nombre = tipoDto.Nombre,
                Signo = tipoDto.Signo,
                Estado = true
            };

            _context.TipoMovimientoInventario.Add(nuevoTipo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTipoMovimiento), new { id = nuevoTipo.Codigo_tipo }, nuevoTipo);
        }

        [HttpPut("tipos-movimiento/{id}")]
        public async Task<IActionResult> PutTipoMovimiento(int id, [FromBody] TipoMovimientoInventarioCreateDTO tipoDto)
        {
            var tipoMovimiento = await _context.TipoMovimientoInventario.FindAsync(id);
            if (tipoMovimiento == null || !tipoMovimiento.Estado)
            {
                return NotFound($"No se encontró el tipo de movimiento con ID {id}.");
            }

            tipoMovimiento.Nombre = tipoDto.Nombre;
            tipoMovimiento.Signo = tipoDto.Signo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("tipos-movimiento/{id}")]
        public async Task<IActionResult> DeleteTipoMovimiento(int id)
        {
            var tipoMovimiento = await _context.TipoMovimientoInventario.FindAsync(id);
            if (tipoMovimiento == null)
            {
                return NotFound($"No se encontró el tipo de movimiento con ID {id}.");
            }

            // Opcional: Validar que no se use en ningún comprobante antes de borrar.
            var enUso = await _context.CabeceraComprobanteInventario.AnyAsync(c => c.TipoMovimiento == id);
            if (enUso)
            {
                return BadRequest("No se puede eliminar el tipo de movimiento porque ya está siendo utilizado en comprobantes.");
            }

            tipoMovimiento.Estado = false; // Borrado lógico
            await _context.SaveChangesAsync();

            return NoContent();
        }


        // =====================================================
        // ENDPOINTS PARA COMPROBANTES DE INVENTARIO (CRUD COMPLETO)
        // =====================================================

        /// <summary>
        /// Obtiene una lista de todos los comprobantes de inventario.
        /// </summary>
        [HttpGet("comprobantes")]
        public async Task<IActionResult> GetComprobantes()
        {
            var comprobantes = await _context.CabeceraComprobanteInventario
                .Include(c => c.TipoMovimientoInventario)
                //.Include(c => c.TipoMovimiento)
                .OrderByDescending(c => c.Fecha)
                .Select(c => new ComprobanteInventarioViewDTO
                {
                    NumeroComprobante = c.NumeroComprobante,
                    Fecha = c.Fecha,
                    //NombreTipoMovimiento = c.TipoMovimientoInventario.Nombre,
                    //TipoMovimiento = comprobante.TipoMovimientoInventario.Codigo_tipo,
                    //NombreTipoMovimiento = c.TipoMovimientoInventario.Nombre,
                    //NombreTipoMovimiento = c.TipoMovimiento,
                    Observaciones = c.Observaciones,
                    TotalComprobante = c.TotalComprobante,
                    Anulado = !c.Estado // Estado = false significa que está anulado
                }).ToListAsync();

            return Ok(comprobantes);
        }



        // =====================================================
        // ENDPOINTS PARA COMPROBANTES DE INVENTARIO (LÓGICA PRINCIPAL)
        // =====================================================

        [HttpPost("comprobantes")]
        public async Task<IActionResult> PostComprobanteInventario([FromBody] CabeceraComprobanteInventarioCreateDTO comprobanteDto)
        {
            if (!ModelState.IsValid || comprobanteDto.Detalles == null || !comprobanteDto.Detalles.Any())
            {
                return BadRequest(new { message = "El comprobante debe tener al menos un detalle." });
            }

            // Usamos una transacción para asegurar que todas las operaciones se completen con éxito.
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var tipoMovimiento = await _context.TipoMovimientoInventario.FindAsync(comprobanteDto.TipoMovimiento);
                if (tipoMovimiento == null || !tipoMovimiento.Estado)
                {
                    return BadRequest(new { message = "El tipo de movimiento especificado no es válido." });
                }

                // 1. Crear y guardar cabecera de inventario
                var cabeceraInventario = new CabeceraComprobanteInventario
                {
                    Fecha = comprobanteDto.Fecha,
                    TipoMovimiento = comprobanteDto.TipoMovimiento,
                    Observaciones = comprobanteDto.Observaciones,
                    TotalComprobante = comprobanteDto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario) // Calcular total
                };
                _context.CabeceraComprobanteInventario.Add(cabeceraInventario);
                await _context.SaveChangesAsync();

                // Lógica que reemplaza al trigger 'tr_ActualizarSaldoInventario'

                // 2. Procesar detalles de inventario
                foreach (var detalleDto in comprobanteDto.Detalles)
                {
                    var articulo = await _context.Articulos.FindAsync(detalleDto.CodigoArticulo);
                    if (articulo == null) throw new Exception($"Artículo con código {detalleDto.CodigoArticulo} no encontrado.");


                    if (tipoMovimiento.Signo < 0 && articulo.SaldoActual < detalleDto.Cantidad)

                    {
                        throw new Exception($"Saldo insuficiente para el artículo '{articulo.Nombre}'.");
                    }

                    articulo.SaldoActual += (detalleDto.Cantidad * tipoMovimiento.Signo);

                    var detalleInventario = new DetalleComprobanteInventario
                    {
                        NumeroComprobante = cabeceraInventario.NumeroComprobante,
                        CodigoArticulo = detalleDto.CodigoArticulo,
                        Cantidad = detalleDto.Cantidad,
                        PrecioUnitario = detalleDto.PrecioUnitario
                    };
                    _context.DetalleComprobanteInventario.Add(detalleInventario);

                    //totalComprobanteCalculado += (detalleInventario.Cantidad * detalleInventario.PrecioUnitario);
                }
                //cabeceraInventario.TotalComprobante = totalComprobanteCalculado;
                // 3. Lógica para el asiento contable automático
                int? numeroAsientoContable = null;
                // Asumimos que el tipo de movimiento de compra se llama "Compra"
                if (tipoMovimiento.Nombre.ToUpper() == "COMPRA")
                {
                    var cuentaInventario = _configuration["CuentasContables:Inventarios"];
                    var cuentaPorPagar = _configuration["CuentasContables:CuentasPorPagar"];
                    var cabeceraContable = new CabeceraComprobanteContable
                    {
                        fecha = cabeceraInventario.Fecha,
                        observaciones = $"Asiento por compra, comprobante inv. #{cabeceraInventario.NumeroComprobante}",
                        total_debe = cabeceraInventario.TotalComprobante,
                        total_haber = cabeceraInventario.TotalComprobante,
                        origen = "INVENTARIOS",
                        numero_documento_origen = cabeceraInventario.NumeroComprobante
                    };
                    _context.CabeceraComprobanteContable.Add(cabeceraContable);
                    await _context.SaveChangesAsync();

                    _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaInventario, debe = cabeceraInventario.TotalComprobante, haber = 0 });
                    _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaPorPagar, debe = 0, haber = cabeceraInventario.TotalComprobante });
                }

                // 4. Guardar todos los cambios (inventario y contabilidad) y confirmar la transacción

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var responseMessage = $"Comprobante de inventario N° {cabeceraInventario.NumeroComprobante} guardado con éxito.";
                if (numeroAsientoContable.HasValue)
                {
                    responseMessage += $" Se generó el asiento contable N° {numeroAsientoContable.Value}.";
                }
                return Ok(new { message = responseMessage, numeroComprobante = cabeceraInventario.NumeroComprobante });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // Aquí podrías registrar el error `ex` en un sistema de logging
                return StatusCode(500, new { message = "Ocurrió un error inesperado al procesar el comprobante.", error = ex.Message });
            }
        }

        [HttpGet("comprobantes/{id}")]
        public async Task<IActionResult> GetComprobanteInventario(int id)
        {
            var comprobante = await _context.CabeceraComprobanteInventario
                .Include(c => c.Detalles) // Incluimos los detalles
                    .ThenInclude(d => d.Articulo) // E incluimos la información del artículo en cada detalle
                .Include(c => c.TipoMovimientoInventario) // Incluimos la info del tipo de movimiento
                .FirstOrDefaultAsync(c => c.NumeroComprobante == id);

            if (comprobante == null)
            {
                return NotFound();
            }

            // Mapeamos a un DTO para no exponer las entidades completas
            var comprobanteDto = new CabeceraComprobanteInventarioDTO
            {
                NumeroComprobante = comprobante.NumeroComprobante,
                Fecha = comprobante.Fecha,
                TipoMovimiento = comprobante.TipoMovimientoInventario.Codigo_tipo,
                Observaciones = comprobante.Observaciones,
                TotalComprobante = comprobante.TotalComprobante,
                Detalles = comprobante.Detalles.Select(d => new DetalleComprobanteInventarioDTO
                {
                    NombreArticulo = d.Articulo.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                }).ToList()
            };


            return Ok(comprobanteDto);
        }

        // =====================================================
        // ENDPOINTS PARA REPORTES
        // =====================================================

        /// <summary>
        /// Calcula y devuelve el saldo de todos los artículos a una fecha de corte específica.
        /// </summary>
        /// <param name="request">Objeto que contiene la fecha de corte.</param>
        /// <returns>Una lista de artículos con su saldo calculado.</returns>
        [HttpPost("reportes/saldos-a-fecha")]
        public async Task<IActionResult> GetReporteSaldosAFecha([FromBody] ReporteSaldosRequestDTO request)
        {
            // Obtener todos los movimientos de inventario hasta la fecha de corte.
            var movimientos = await _context.DetalleComprobanteInventario
                .Include(d => d.CabeceraComprobanteInventario.TipoMovimientoInventario)
                .Include(d => d.Articulo)
                .Where(d => d.CabeceraComprobanteInventario.Fecha <= request.FechaCorte && d.Articulo.Estado)
                .ToListAsync();

            // Agrupar los movimientos por artículo y calcular el saldo en memoria.
            var saldosCalculados = movimientos
                .GroupBy(d => new { d.CodigoArticulo, d.Articulo.Nombre })
                .Select(g => new SaldoArticuloDTO
                {
                    NombreArticulo = g.Key.Nombre,
                    SaldoCalculado = g.Sum(d => d.Cantidad * d.CabeceraComprobanteInventario.TipoMovimientoInventario.Signo)
                })
                .Where(s => s.SaldoCalculado != 0) // Opcional: Filtra artículos con saldo cero para un reporte más limpio.
                .OrderBy(s => s.NombreArticulo)
                .ToList();

            return Ok(saldosCalculados);
        }

        [HttpPost("reportes/movimientos-cruzados")]
        public async Task<IActionResult> GetReporteMovimientosCruzados([FromBody] ReporteMovimientosRequestDTO request)
        {
            // Ajustar la fecha de fin para que incluya todo el día.
            var fechaFinAjustada = request.FechaFin.Date.AddDays(1).AddTicks(-1);

            var movimientos = await _context.DetalleComprobanteInventario
                .Include(d => d.Articulo)
                .Include(d => d.CabeceraComprobanteInventario.TipoMovimientoInventario)
                .Where(d => d.CabeceraComprobanteInventario.Fecha >= request.FechaInicio &&
                              d.CabeceraComprobanteInventario.Fecha <= fechaFinAjustada &&
                              d.Articulo.Estado)
                .GroupBy(d => new {
                    d.Articulo.Nombre,
                    TipoMovimiento = d.CabeceraComprobanteInventario.TipoMovimientoInventario.Nombre
                })
                .Select(g => new MovimientoCruzadoDTO
                {
                    NombreArticulo = g.Key.Nombre,
                    NombreTipoMovimiento = g.Key.TipoMovimiento,
                    TotalCantidad = g.Sum(d => d.Cantidad)
                })
                .OrderBy(r => r.NombreArticulo)
                .ThenBy(r => r.NombreTipoMovimiento)
                .ToListAsync();

            return Ok(movimientos);
        }
    }
}
