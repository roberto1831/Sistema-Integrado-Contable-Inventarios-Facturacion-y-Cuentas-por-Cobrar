using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Context;
using Backend.Entities.Contabilidad;
using Backend.DTO.Contabilidad;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Backend.DTO.Comun;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContabilidadController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContabilidadController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("tipos-cuenta")]
        public async Task<ActionResult<IEnumerable<TipoCuentaDTO>>> GetTiposCuenta()
        {
            // Usamos un DTO para enviar solo los datos necesarios
            return await _context.TipoCuenta
                .Where(t => t.estado) // Asumiendo que tienes un borrado lógico
                .Select(t => new TipoCuentaDTO
                {
                    CodigoTipo = t.codigo_tipo,
                    Nombre = t.nombre,
                    Naturaleza = t.naturaleza
                })
                .ToListAsync();
        }


        [HttpGet("tipos-cuenta/{id}")]
        public async Task<ActionResult<TipoCuentaDTO>> GetTipoCuenta(int id)
        {
            var tipoCuenta = await _context.TipoCuenta.FindAsync(id);

            if (tipoCuenta == null || !tipoCuenta.estado)
            {
                return NotFound($"No se encontró el tipo de cuenta con ID {id}.");
            }

            var dto = new TipoCuentaDTO
            {
                CodigoTipo = tipoCuenta.codigo_tipo,
                Nombre = tipoCuenta.nombre,
                Naturaleza = tipoCuenta.naturaleza
            };

            return Ok(dto);
        }

        [HttpPost("tipos-cuenta")]
        public async Task<ActionResult<TipoCuenta>> PostTipoCuenta(TipoCuentaCreateDTO tipoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoCuenta = new TipoCuenta
            {
                nombre = tipoDto.Nombre,
                naturaleza = tipoDto.Naturaleza,
                estado = true
            };

            _context.TipoCuenta.Add(tipoCuenta);
            await _context.SaveChangesAsync();

            var dto = new TipoCuentaDTO
            {
                CodigoTipo = tipoCuenta.codigo_tipo,
                Nombre = tipoCuenta.nombre,
                Naturaleza = tipoCuenta.naturaleza
            };

            return CreatedAtAction(nameof(GetTipoCuenta), new { id = tipoCuenta.codigo_tipo }, dto);
        }

        [HttpPut("tipos-cuenta/{id}")]
        public async Task<IActionResult> PutTipoCuenta(int id, [FromBody] TipoCuentaCreateDTO tipoDto) // Reutilizamos el DTO de creación
        {
            var tipoCuenta = await _context.TipoCuenta.FindAsync(id);
            if (tipoCuenta == null || !tipoCuenta.estado)
            {
                return NotFound($"No se encontró el tipo de cuenta con ID {id}.");
            }

            tipoCuenta.nombre = tipoDto.Nombre;
            tipoCuenta.naturaleza = tipoDto.Naturaleza;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("tipos-cuenta/{id}")]
        public async Task<IActionResult> DeleteTipoCuenta(int id)
        {
            var tipoCuenta = await _context.TipoCuenta.FindAsync(id);
            if (tipoCuenta == null)
            {
                return NotFound($"No se encontró el tipo de cuenta con ID {id}.");
            }

            // Opcional: Validar que no haya cuentas contables usando este tipo
            var enUso = await _context.Cuentas.AnyAsync(c => c.codigo_tipo == id);
            if (enUso)
            {
                return BadRequest("No se puede eliminar este tipo porque ya está siendo utilizado por cuentas contables.");
            }

            tipoCuenta.estado = false; // Borrado lógico
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // --- CRUD para Cuentas Contables ---
        [HttpGet("cuentas")]
        public async Task<ActionResult<IEnumerable<CuentaDTO>>> GetCuentas()
        {
            // Unimos con TipoCuenta para obtener el nombre y ordenamos por código
            return await _context.Cuentas
                .Include(c => c.TipoCuenta)
                .Where(c => c.estado) // Asumiendo borrado lógico
                .Select(c => new CuentaDTO
                {
                    CodigoCuenta = c.codigo_cuenta,
                    Nombre = c.nombre,
                    CodigoTipo = c.codigo_tipo,
                    NombreTipoCuenta = c.TipoCuenta.nombre,
                    SaldoActual = c.saldo_actual
                })
                .OrderBy(c => c.CodigoCuenta)
                .ToListAsync();
        }

        [HttpGet("cuentas/{codigo}")]
        public async Task<ActionResult<CuentaDTO>> GetCuenta(string codigo)
        {
            var cuenta = await _context.Cuentas
                .Include(c => c.TipoCuenta)
                .Where(c => c.codigo_cuenta == codigo && c.estado)
                .Select(c => new CuentaDTO
                {
                    CodigoCuenta = c.codigo_cuenta,
                    Nombre = c.nombre,
                    CodigoTipo = c.codigo_tipo,
                    NombreTipoCuenta = c.TipoCuenta.nombre,
                    SaldoActual = c.saldo_actual
                })
                .FirstOrDefaultAsync();

            if (cuenta == null)
            {
                return NotFound($"No se encontró la cuenta con código {codigo}.");
            }
            return Ok(cuenta);
        }

        [HttpPost("cuentas")]
        public async Task<ActionResult<Cuenta>> PostCuenta([FromBody] CuentaCreateDTO cuentaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar que el código de cuenta no exista
            if (await _context.Cuentas.AnyAsync(c => c.codigo_cuenta == cuentaDto.CodigoCuenta))
            {
                return BadRequest($"Ya existe una cuenta con el código {cuentaDto.CodigoCuenta}.");
            }

            var cuenta = new Cuenta
            {
                codigo_cuenta = cuentaDto.CodigoCuenta,
                nombre = cuentaDto.Nombre,
                codigo_tipo = cuentaDto.CodigoTipo,
                saldo_actual = 0, // El saldo inicial siempre es 0
                estado = true
            };

            _context.Cuentas.Add(cuenta);
            await _context.SaveChangesAsync();

            var dto = new CuentaDTO { CodigoCuenta = cuenta.codigo_cuenta, Nombre = cuenta.nombre };
            return CreatedAtAction(nameof(GetCuenta), new { codigo = cuenta.codigo_cuenta }, dto);
        }

        [HttpPut("cuentas/{codigo}")]
        public async Task<IActionResult> PutCuenta(string codigo, [FromBody] CuentaUpdateDTO cuentaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cuenta = await _context.Cuentas.FindAsync(codigo);
            if (cuenta == null || !cuenta.estado)
            {
                return NotFound($"No se encontró la cuenta con código {codigo}.");
            }

            // Solo permitimos actualizar el nombre y el tipo
            cuenta.nombre = cuentaDto.Nombre ?? cuenta.nombre;
            cuenta.codigo_tipo = cuentaDto.CodigoTipo ?? cuenta.codigo_tipo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("cuentas/{codigo}")]
        public async Task<IActionResult> DeleteCuenta(string codigo)
        {
            var cuenta = await _context.Cuentas.FindAsync(codigo);
            if (cuenta == null)
            {
                return NotFound($"No se encontró la cuenta con código {codigo}.");
            }

            // Validaciones importantes antes de borrar
            if (cuenta.saldo_actual != 0)
            {
                return BadRequest("No se puede eliminar una cuenta con saldo distinto de cero.");
            }
            var enUso = await _context.DetalleComprobanteContable.AnyAsync(d => d.codigo_cuenta == codigo);
            if (enUso)
            {
                return BadRequest("No se puede eliminar la cuenta porque tiene movimientos asociados.");
            }

            cuenta.estado = false; // Borrado lógico
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // --- CRUD para Comprobantes Contables ---

        [HttpPost("comprobantes")]
        public async Task<IActionResult> RegistrarComprobante([FromBody] ComprobanteContableCreateDTO comprobanteDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validación #1: Asiento descuadrado
            var totalDebe = comprobanteDto.Detalles.Sum(d => d.Debe);
            var totalHaber = comprobanteDto.Detalles.Sum(d => d.Haber);
            if (totalDebe != totalHaber)
            {
                return BadRequest("El asiento contable está descuadrado. El total de débitos debe ser igual al total de créditos.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Crear Cabecera
                var cabecera = new CabeceraComprobanteContable
                {
                    fecha = comprobanteDto.Fecha,
                    observaciones = comprobanteDto.Observaciones,
                    total_debe = totalDebe,
                    total_haber = totalHaber,
                    origen = "MANUAL",
                    estado = true
                };
                _context.CabeceraComprobanteContable.Add(cabecera);
                await _context.SaveChangesAsync(); // Guardar para obtener el ID de la cabecera

                // Crear Detalles y actualizar saldos de cuentas
                foreach (var detalleDto in comprobanteDto.Detalles)
                {
                    var detalle = new DetalleComprobanteContable
                    {
                        numero_comprobante = cabecera.numero_comprobante,
                        codigo_cuenta = detalleDto.CodigoCuenta,
                        debe = detalleDto.Debe,
                        haber = detalleDto.Haber,
                        descripcion = detalleDto.Descripcion
                    };
                    _context.DetalleComprobanteContable.Add(detalle);

                    // Actualizar saldo de la cuenta
                    var cuentaAfectada = await _context.Cuentas.FindAsync(detalleDto.CodigoCuenta);
                    if (cuentaAfectada == null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest($"La cuenta con código '{detalleDto.CodigoCuenta}' no existe.");
                    }
                    var naturaleza = (await _context.TipoCuenta.FindAsync(cuentaAfectada.codigo_tipo)).naturaleza;

                    if (naturaleza == 'D') // Deudora
                    {
                        cuentaAfectada.saldo_actual += detalle.debe - detalle.haber;
                    }
                    else // Acreedora
                    {
                        cuentaAfectada.saldo_actual += detalle.haber - detalle.debe;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Comprobante registrado exitosamente.", numeroComprobante = cabecera.numero_comprobante });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("comprobantes/{id}")]
        public async Task<ActionResult<ComprobanteContableDTO>> GetComprobante(int id)
        {
            var comprobante = await _context.CabeceraComprobanteContable
               .Where(c => c.numero_comprobante == id)
               .Select(c => new ComprobanteContableDTO
               {
                   NumeroComprobante = c.numero_comprobante,
                   Fecha = c.fecha,
                   Observaciones = c.observaciones,
                   TotalDebe = c.total_debe,
                   TotalHaber = c.total_haber,
                   Cuadrado = c.cuadrado,
                   Origen = c.origen,
                   Detalles = c.Detalles.Select(d => new DetalleComprobanteDTO
                   {
                       IdDetalle = d.id_detalle,
                       CodigoCuenta = d.codigo_cuenta,
                       NombreCuenta = d.Cuenta.nombre,
                       Debe = d.debe,
                       Haber = d.haber,
                       Descripcion = d.descripcion
                   }).ToList()
               })
               .FirstOrDefaultAsync();

            if (comprobante == null)
            {
                return NotFound();
            }

            return comprobante;
        }

        // --- REPORTES ---

        [HttpPost("reportes/balance-general")]
        public async Task<ActionResult<BalanceGeneralDTO>> GetBalanceGeneral([FromBody] ReporteRequestDTO request)
        {
            try
            {
                var fechaFin = request.FechaFin.Date.AddDays(1).AddSeconds(-1);

                // Obtener todas las cuentas activas con su tipo
                var cuentas = await _context.Cuentas
                    .Include(c => c.TipoCuenta)
                    .Where(c => c.estado)
                    .ToListAsync();

                // Obtener movimientos hasta la fecha de corte
                var movimientos = await _context.DetalleComprobanteContable
                    .Include(d => d.CabeceraComprobanteContable)
                    .Include(d => d.Cuenta)
                    .ThenInclude(c => c.TipoCuenta)
                    .Where(d => d.CabeceraComprobanteContable.fecha <= fechaFin &&
                                d.CabeceraComprobanteContable.estado)
                    .ToListAsync();

                // Calcular saldos por cuenta
                var saldosCuentas = new Dictionary<string, decimal>();
                foreach (var movimiento in movimientos)
                {
                    if (!saldosCuentas.ContainsKey(movimiento.codigo_cuenta))
                    {
                        saldosCuentas[movimiento.codigo_cuenta] = 0;
                    }

                    if (movimiento.Cuenta.TipoCuenta.naturaleza == 'D')
                    {
                        saldosCuentas[movimiento.codigo_cuenta] += movimiento.debe - movimiento.haber;
                    }
                    else
                    {
                        saldosCuentas[movimiento.codigo_cuenta] += movimiento.haber - movimiento.debe;
                    }
                }

                // Construir jerarquía de cuentas
                var cuentasDict = cuentas.ToDictionary(c => c.codigo_cuenta);
                var cuentasRaiz = cuentas.Where(c => string.IsNullOrEmpty(c.cuenta_padre)).ToList();

                // Función recursiva para construir árbol
                CuentaBalanceDTO ConstruirArbol(Cuenta cuenta, int nivel)
                {
                    var dto = new CuentaBalanceDTO
                    {
                        Codigo = cuenta.codigo_cuenta,
                        Nombre = cuenta.nombre,
                        Saldo = saldosCuentas.GetValueOrDefault(cuenta.codigo_cuenta, 0),
                        Nivel = nivel
                    };

                    // Agregar subcuentas
                    var subCuentas = cuentas.Where(c => c.cuenta_padre == cuenta.codigo_cuenta);
                    foreach (var subCuenta in subCuentas)
                    {
                        dto.SubCuentas.Add(ConstruirArbol(subCuenta, nivel + 1));
                    }

                    // Sumar saldos de subcuentas si es necesario
                    if (dto.SubCuentas.Any())
                    {
                        dto.Saldo = dto.SubCuentas.Sum(sc => sc.Saldo);
                    }

                    return dto;
                }

                // Construir reporte por tipo
                var balance = new BalanceGeneralDTO();

                // Activos (tipo 1)
                var activos = cuentasRaiz.Where(c => c.codigo_tipo == 1).ToList();
                foreach (var activo in activos)
                {
                    balance.Activos.Add(ConstruirArbol(activo, 0));
                    balance.TotalActivos += balance.Activos.Last().Saldo;
                }

                // Pasivos (tipo 2)
                var pasivos = cuentasRaiz.Where(c => c.codigo_tipo == 2).ToList();
                foreach (var pasivo in pasivos)
                {
                    balance.Pasivos.Add(ConstruirArbol(pasivo, 0));
                    balance.TotalPasivos += balance.Pasivos.Last().Saldo;
                }

                // Patrimonio (tipo 3)
                var patrimonio = cuentasRaiz.Where(c => c.codigo_tipo == 3).ToList();
                foreach (var pat in patrimonio)
                {
                    balance.Patrimonio.Add(ConstruirArbol(pat, 0));
                    balance.TotalPatrimonio += balance.Patrimonio.Last().Saldo;
                }

                return Ok(balance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        /*
        [HttpPost("reportes/estado-resultados")]
        public async Task<ActionResult<EstadoResultadosDTO>> GetEstadoResultados([FromBody] ReporteRequestDTO request)
        {
            var movimientos = await _context.DetalleComprobanteContable
                .Include(d => d.CabeceraComprobanteContable)
                .Include(d => d.Cuenta.TipoCuenta)
                .Where(d => d.CabeceraComprobanteContable.fecha >= request.FechaInicio && d.CabeceraComprobanteContable.fecha <= request.FechaFin)
                .ToListAsync();

            var ingresos = movimientos.Where(m => m.Cuenta.TipoCuenta.nombre == "Ingreso").Sum(m => m.haber - m.debe);
            var egresos = movimientos.Where(m => m.Cuenta.TipoCuenta.nombre == "Egreso").Sum(m => m.debe - m.haber);

            // Esto es una simplificación. Se necesita construir la jerarquía como en el balance.

            return Ok(new EstadoResultadosDTO
            {
                TotalIngresos = ingresos,
                TotalEgresos = egresos,
                UtilidadOPerdida = ingresos - egresos
            });
        }
        */

        [HttpPost("reportes/estado-resultados")]
        public async Task<ActionResult<EstadoResultadosDTO>> GetEstadoResultados([FromBody] ReporteRequestDTO request)
        {
            try
            {
                var fechaFin = request.FechaFin.Date.AddDays(1).AddSeconds(-1);

                // Obtener todas las cuentas activas con su tipo
                var cuentas = await _context.Cuentas
                    .Include(c => c.TipoCuenta)
                    .Where(c => c.estado && (c.codigo_tipo == 4 || c.codigo_tipo == 5)) // Solo cuentas de Ingresos y Egresos
                    .ToListAsync();

                // Obtener movimientos en el rango de fechas
                var movimientos = await _context.DetalleComprobanteContable
                    .Include(d => d.CabeceraComprobanteContable)
                    .Include(d => d.Cuenta)
                    .ThenInclude(c => c.TipoCuenta)
                    .Where(d => d.CabeceraComprobanteContable.fecha >= request.FechaInicio &&
                                d.CabeceraComprobanteContable.fecha <= fechaFin &&
                                d.CabeceraComprobanteContable.estado)
                    .ToListAsync();

                // Calcular saldos por cuenta
                var saldosCuentas = new Dictionary<string, decimal>();
                foreach (var movimiento in movimientos)
                {
                    if (!saldosCuentas.ContainsKey(movimiento.codigo_cuenta))
                    {
                        saldosCuentas[movimiento.codigo_cuenta] = 0;
                    }

                    if (movimiento.Cuenta.TipoCuenta.naturaleza == 'D')
                    {
                        saldosCuentas[movimiento.codigo_cuenta] += movimiento.debe - movimiento.haber;
                    }
                    else
                    {
                        saldosCuentas[movimiento.codigo_cuenta] += movimiento.haber - movimiento.debe;
                    }
                }

                // Construir jerarquía de cuentas para Ingresos y Egresos
                var cuentasDict = cuentas.ToDictionary(c => c.codigo_cuenta);
                var cuentasRaiz = cuentas.Where(c => string.IsNullOrEmpty(c.cuenta_padre)).ToList();

                // Función recursiva para construir árbol
                CuentaBalanceDTO ConstruirArbol(Cuenta cuenta, int nivel)
                {
                    var dto = new CuentaBalanceDTO
                    {
                        Codigo = cuenta.codigo_cuenta,
                        Nombre = cuenta.nombre,
                        Saldo = saldosCuentas.GetValueOrDefault(cuenta.codigo_cuenta, 0),
                        Nivel = nivel
                    };

                    // Agregar subcuentas
                    var subCuentas = cuentas.Where(c => c.cuenta_padre == cuenta.codigo_cuenta);
                    foreach (var subCuenta in subCuentas)
                    {
                        dto.SubCuentas.Add(ConstruirArbol(subCuenta, nivel + 1));
                    }

                    // Sumar saldos de subcuentas si es necesario
                    if (dto.SubCuentas.Any())
                    {
                        dto.Saldo = dto.SubCuentas.Sum(sc => sc.Saldo);
                    }

                    return dto;
                }

                // Construir reporte
                var estadoResultados = new EstadoResultadosDTO();

                // Ingresos (tipo 4)
                var ingresos = cuentasRaiz.Where(c => c.codigo_tipo == 4).ToList();
                foreach (var ingreso in ingresos)
                {
                    var cuentaArbol = ConstruirArbol(ingreso, 0);
                    estadoResultados.Ingresos.Add(cuentaArbol);
                    estadoResultados.TotalIngresos += cuentaArbol.Saldo;
                }

                // Egresos (tipo 5)
                var egresos = cuentasRaiz.Where(c => c.codigo_tipo == 5).ToList();
                foreach (var egreso in egresos)
                {
                    var cuentaArbol = ConstruirArbol(egreso, 0);
                    estadoResultados.Egresos.Add(cuentaArbol);
                    estadoResultados.TotalEgresos += cuentaArbol.Saldo;
                }

                return Ok(estadoResultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
    }
}
