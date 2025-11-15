using Backend.Context;
using Backend.DTO.CuentasPorCobrar;
using Backend.Entities.CuentasPorCobrar;
using Backend.Entities.Contabilidad;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Backend.DTO.Comun;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasPorCobrarController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        // Asume que estas son las cuentas para el asiento de pago
        //private const string CUENTA_BANCOS = "1.1.1.01"; // O la cuenta de Caja/Banco que corresponda
        //private const string CUENTA_CXC = "1.1.2.01"; // Cuentas por Cobrar Clientes

        public CuentasPorCobrarController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // =============================================
        // FORMULARIO SIMPLE: COBRADOR
        // =============================================
        [HttpGet("cobradores")]
        public async Task<IActionResult> GetCobradores()
        {
            //return Ok(await _context.Cobradores.Where(c => c.estado).ToListAsync());
            return Ok(await _context.Cobradores
            .Where(c => c.estado)
            .Select(c => new CobradorDTO
            {
                Cedula = c.cedula,
                Nombre = c.nombre,
                Direccion = c.direccion,
                Telefono = c.telefono
            }).ToListAsync());
        }

        [HttpGet("cobradores/{cedula}")]
        public async Task<IActionResult> GetCobrador(string cedula)
        {
            var cobrador = await _context.Cobradores.FindAsync(cedula);
            if (cobrador == null || !cobrador.estado)
            {
                return NotFound($"No se encontró el cobrador con cédula {cedula}.");
            }

            // Devolvemos el DTO
            var cobradorDto = new CobradorDTO
            {
                Cedula = cobrador.cedula,
                Nombre = cobrador.nombre,
                Direccion = cobrador.direccion,
                Telefono = cobrador.telefono
            };

            return Ok(cobradorDto);
        }

        [HttpPost("cobradores")]
        public async Task<IActionResult> CreateCobrador([FromBody] CobradorCreateDTO cobradorDto)
        {
            // El model binding de .NET usa el DTO con PascalCase
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _context.Cobradores.AnyAsync(c => c.cedula == cobradorDto.Cedula))
            {
                return BadRequest("Ya existe un cobrador con la misma cédula.");
            }

            var cobrador = new Cobrador
            {
                cedula = cobradorDto.Cedula,
                nombre = cobradorDto.Nombre,
                direccion = cobradorDto.Direccion,
                telefono = cobradorDto.Telefono,
                estado = true
            };

            _context.Cobradores.Add(cobrador);
            await _context.SaveChangesAsync();

            // Retornamos el objeto creado usando el DTO de vista
            var cobradorCreadoDto = new CobradorDTO
            {
                Cedula = cobrador.cedula,
                Nombre = cobrador.nombre,
                Direccion = cobrador.direccion,
                Telefono = cobrador.telefono
            };

            return CreatedAtAction(nameof(GetCobrador), new { cedula = cobrador.cedula }, cobradorCreadoDto);
        }

        [HttpPut("cobradores/{cedula}")]
        public async Task<IActionResult> UpdateCobrador(string cedula, [FromBody] CobradorUpdateDTO cobradorDto)
        {
            var cobrador = await _context.Cobradores.FindAsync(cedula);
            if (cobrador == null || !cobrador.estado)
            {
                return NotFound($"No se encontró el cobrador con cédula {cedula}.");
            }

            // Actualizamos los campos que vienen en el DTO
            cobrador.nombre = cobradorDto.Nombre ?? cobrador.nombre;
            cobrador.direccion = cobradorDto.Direccion ?? cobrador.direccion;
            cobrador.telefono = cobradorDto.Telefono ?? cobrador.telefono;

            await _context.SaveChangesAsync();
            return NoContent(); // Respuesta estándar para PUT exitoso
        }

        [HttpDelete("cobradores/{cedula}")]
        public async Task<IActionResult> DeleteCobrador(string cedula)
        {
            var cobrador = await _context.Cobradores.FindAsync(cedula);
            if (cobrador == null)
            {
                return NotFound($"No se encontró el cobrador con cédula {cedula}.");
            }

            // Usamos borrado lógico
            cobrador.estado = false;
            await _context.SaveChangesAsync();

            return NoContent(); // Respuesta estándar para DELETE exitoso
        }


        // =============================================
        // FORMULARIO SIMPLE: FORMA DE PAGO
        // =============================================

        [HttpGet("formas-pago")]
        public async Task<IActionResult> GetFormasPago()
        {
            // Es una buena práctica usar DTOs para no exponer la entidad completa.
            return Ok(await _context.FormaPago
                .Where(f => f.estado)
                .Select(f => new FormaPagoDTO
                {
                    CodigoForma = f.codigo_forma, // Asegúrate que la PK se llame 'codigo_forma' en tu entidad
                    Nombre = f.nombre
                })
                .ToListAsync());
        }

        [HttpGet("formas-pago/{id}")]
        public async Task<IActionResult> GetFormaPago(int id)
        {
            var formaPago = await _context.FormaPago.FindAsync(id);
            if (formaPago == null || !formaPago.estado)
            {
                return NotFound($"No se encontró la forma de pago con ID {id}.");
            }

            var dto = new FormaPagoDTO { CodigoForma = formaPago.codigo_forma, Nombre = formaPago.nombre };
            return Ok(dto);
        }

        [HttpPost("formas-pago")]
        public async Task<IActionResult> CreateFormaPago([FromBody] FormaPagoCreateDTO formaPagoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var formaPago = new FormaPago
            {
                nombre = formaPagoDto.Nombre,
                estado = true
            };
            _context.FormaPago.Add(formaPago);
            await _context.SaveChangesAsync();

            var dto = new FormaPagoDTO { CodigoForma = formaPago.codigo_forma, Nombre = formaPago.nombre };
            return CreatedAtAction(nameof(GetFormaPago), new { id = formaPago.codigo_forma }, dto);
        }

        [HttpPut("formas-pago/{id}")]
        public async Task<IActionResult> UpdateFormaPago(int id, [FromBody] FormaPagoCreateDTO formaPagoDto) // Reusamos el CreateDTO
        {
            var formaPago = await _context.FormaPago.FindAsync(id);
            if (formaPago == null || !formaPago.estado)
            {
                return NotFound($"No se encontró la forma de pago con ID {id}.");
            }

            formaPago.nombre = formaPagoDto.Nombre;
            formaPago.requiere_referencia = formaPagoDto.RequiereReferencia;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("formas-pago/{id}")]
        public async Task<IActionResult> DeleteFormaPago(int id)
        {
            var formaPago = await _context.FormaPago.FindAsync(id);
            if (formaPago == null)
            {
                return NotFound($"No se encontró la forma de pago con ID {id}.");
            }

            // Opcional: Validar que no esté en uso antes de eliminar
            var enUso = await _context.DetallePagos.AnyAsync(p => p.codigo_forma == id);
            if (enUso)
            {
                return BadRequest("No se puede eliminar la forma de pago porque ya está siendo utilizada.");
            }

            formaPago.estado = false; // Borrado lógico
            await _context.SaveChangesAsync();

            return NoContent();
        }



        // =============================================
        // FORMULARIO COMPLEJO: REGISTRO DE PAGOS
        // =============================================

        /// <summary>
        /// Obtiene todas las facturas que tienen un saldo pendiente de pago.
        /// </summary>
        [HttpGet("facturas-pendientes")]
        public async Task<IActionResult> GetFacturasPendientes()
        {
            var facturas = await _context.CabeceraCuentasPorCobrar
                .Include(c => c.Cliente)
                .Where(c => c.saldo_pendiente > 0 && c.estado != "PAGADO_TOTAL")
                .Select(c => new
                {
                    c.id_cuenta,
                    c.numero_factura,
                    c.fecha_factura,
                    c.valor_factura,
                    c.saldo_pendiente,
                    Cliente = new { c.Cliente.ruc, c.Cliente.nombre }
                })
                .OrderBy(c => c.fecha_factura)
                .ToListAsync();
            return Ok(facturas);
        }


        /// <summary>
        /// Registra un nuevo pago para una factura, actualiza el saldo y crea el asiento contable.
        /// </summary>
        [HttpPost("pagos")]
        public async Task<IActionResult> RegistrarPago([FromBody] DetallePagoCreateDTO pagoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validar la cuenta por cobrar
                var cuentaPorCobrar = await _context.CabeceraCuentasPorCobrar
                                                .FirstOrDefaultAsync(c => c.id_cuenta == pagoDto.IdCuenta);

                if (cuentaPorCobrar == null)
                {
                    return NotFound("La factura especificada no existe en Cuentas por Cobrar.");
                }
                if (pagoDto.ValorPago > cuentaPorCobrar.saldo_pendiente)
                {
                    return BadRequest($"El valor del pago ({pagoDto.ValorPago:C}) no puede ser mayor al saldo pendiente ({cuentaPorCobrar.saldo_pendiente:C}).");
                }

                // 2. Crear el detalle del pago
                var detallePago = new DetallePago
                {
                    id_cuenta = pagoDto.IdCuenta,
                    fecha_pago = pagoDto.FechaPago,
                    valor_pago = pagoDto.ValorPago,
                    codigo_forma = pagoDto.CodigoForma,
                    cedula_cobrador = pagoDto.CedulaCobrador,
                    referencia = pagoDto.Referencia,
                    observaciones = pagoDto.Observaciones
                };
                _context.DetallePagos.Add(detallePago);

                // 3. Actualizar saldo y estado de la cuenta por cobrar
                cuentaPorCobrar.saldo_pendiente -= pagoDto.ValorPago;
                cuentaPorCobrar.estado = (cuentaPorCobrar.saldo_pendiente <= 0) ? "PAGADO_TOTAL" : "PAGADO_PARCIAL";

                // 4. Generar el asiento contable del pago
                var cuentaBancos = _configuration["CuentasContablesCxC:Bancos"];
                var cuentaCxC = _configuration["CuentasContablesCxC:CuentasPorCobrar"];

                var cabeceraContable = new CabeceraComprobanteContable
                {
                    fecha = pagoDto.FechaPago,
                    observaciones = $"Registro de pago para Factura Nro: {cuentaPorCobrar.numero_factura}",
                    origen = "CXC",
                    numero_documento_origen = cuentaPorCobrar.numero_factura,
                    total_debe = pagoDto.ValorPago,
                    total_haber = pagoDto.ValorPago
                };
                _context.CabeceraComprobanteContable.Add(cabeceraContable);
                await _context.SaveChangesAsync(); // Guardar para obtener el ID

                // Detalle del DEBE (Ingreso a Bancos/Caja)
                _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaBancos, debe = pagoDto.ValorPago, haber = 0 });
                // Detalle del HABER (Disminución de Cuentas por Cobrar)
                _context.DetalleComprobanteContable.Add(new DetalleComprobanteContable { numero_comprobante = cabeceraContable.numero_comprobante, codigo_cuenta = cuentaCxC, debe = 0, haber = pagoDto.ValorPago });

                // 5. Guardar todos los cambios y confirmar la transacción
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Pago registrado exitosamente." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Error interno al registrar el pago.", error = ex.Message });
            }
        }

        [HttpPost("reportes/estado-cuenta")]
        public async Task<IActionResult> GetReporteEstadoCuenta([FromBody] ReporteCxCRequestDTO request)
        {
            // Aseguramos que la fecha fin incluya todo el día
            var fechaFinAjustada = request.FechaFin.Date.AddDays(1).AddTicks(-1);

            var estadoCuenta = await _context.CabeceraCuentasPorCobrar
                .Include(c => c.Cliente) // Incluimos el cliente para obtener su nombre
                .Where(c => c.fecha_factura >= request.FechaInicio && c.fecha_factura <= fechaFinAjustada)
                .Select(c => new EstadoCuentaDTO
                {
                    NumeroFactura = c.numero_factura,
                    Cliente = c.Cliente.nombre,
                    ValorFactura = c.valor_factura,
                    SaldoPorCobrar = c.saldo_pendiente
                })
                .OrderBy(r => r.NumeroFactura)
                .ToListAsync();

            return Ok(estadoCuenta);
        }

        [HttpGet("reportes/recaudado-por-cobrador")]
        public async Task<IActionResult> GetReporteRecaudadoPorCobrador(
            [FromQuery] DateTime fechaInicio,
            [FromQuery] DateTime fechaFin)
            {
                try
                {
                    // Ajustar la fecha fin para incluir todo el día
                    var fechaFinAjustada = fechaFin.Date.AddDays(1).AddTicks(-1);

                    var datosReporte = await _context.DetallePagos
                        .Include(p => p.Cobrador)
                        .Include(p => p.FormaPago)
                        .Where(p => p.fecha_pago >= fechaInicio && p.fecha_pago <= fechaFinAjustada)
                        .GroupBy(p => new { p.cedula_cobrador, p.Cobrador.nombre, p.codigo_forma })
                        .Select(g => new
                        {
                            Cobrador = g.Key.nombre,
                            FormaDePago = g.Key.nombre,
                            ValorRecaudado = g.Sum(p => p.valor_pago)
                        })
                        .ToListAsync();

                    return Ok(datosReporte);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Error al generar el reporte", error = ex.Message });
                }
        }

        /// <summary>
        /// Obtiene el total recaudado por cobrador y forma de pago en un rango de fechas.
        /// </summary>
        /// <param name="request">DTO que contiene la fecha de inicio y fin del reporte.</param>
        /// <returns>Una lista plana que el frontend procesará para crear una matriz.</returns>
        [HttpPost("reportes/recaudado-por-cobrador")]
        public async Task<IActionResult> GetReporteRecaudadoPorCobrador([FromBody] ReporteRequestDTO request)
        {
            // Aseguramos que la fecha fin incluya todo el día
            var fechaFinAjustada = request.FechaFin.Date.AddDays(1).AddTicks(-1);

            var data = await _context.DetallePagos
                .Include(p => p.Cobrador)
                .Include(p => p.FormaPago)
                .Where(p => p.fecha_pago >= request.FechaInicio && p.fecha_pago <= fechaFinAjustada)
                .GroupBy(p => new { CobradorNombre = p.Cobrador.nombre, FormaPagoNombre = p.FormaPago.nombre })
                .Select(g => new RecaudadoPorCobradorDTO
                {
                    Cobrador = g.Key.CobradorNombre,
                    FormaDePago = g.Key.FormaPagoNombre,
                    ValorRecaudado = g.Sum(p => p.valor_pago)
                })
                .OrderBy(r => r.Cobrador)
                .ThenBy(r => r.FormaDePago)
                .ToListAsync();

            return Ok(data);
        }
    }
}
