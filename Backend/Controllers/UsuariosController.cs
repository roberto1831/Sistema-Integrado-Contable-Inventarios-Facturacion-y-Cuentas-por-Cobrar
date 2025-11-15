using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Context; // El namespace de tu DbContext
using Backend.Entities.Comun;
using Backend.DTO;
using Backend.DTO.Comun;
using Backend.DTO.Facturacion;
using Backend.Entities.Facturacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class UsuariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDTO>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios
                .Select(u => new UsuarioDTO
                {
                    IdUsuario = u.IdUsuario,
                    NombreUsuario = u.NombreUsuario,
                    NombreCompleto = u.NombreCompleto,
                    Estado = u.Estado,
                    FechaCreacion = u.FechaCreacion
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // GET: api/usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDTO>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            var usuarioDTO = new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Estado = usuario.Estado,
                FechaCreacion = usuario.FechaCreacion
            };

            return Ok(usuarioDTO);
        }

        // POST: api/usuarios
        [HttpPost]
        public async Task<ActionResult<UsuarioDTO>> PostUsuario(UsuarioCreateDTO usuarioCreateDto)
        {
            // Verificar si el nombre de usuario ya existe
            if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario == usuarioCreateDto.NombreUsuario))
            {
                return BadRequest("El nombre de usuario ya está en uso.");
            }

            var usuario = new Usuario
            {
                NombreUsuario = usuarioCreateDto.NombreUsuario,
                NombreCompleto = usuarioCreateDto.NombreCompleto,
                // ¡Aquí hasheamos la contraseña!
                //Contrasena = BCrypt.Net.BCrypt.HashPassword(usuarioCreateDto.Contrasena),
                Contrasena = usuarioCreateDto.Contrasena,
                Estado = true, // Por defecto al crear
                FechaCreacion = DateTime.Now
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // Devolvemos el DTO del usuario creado, no la entidad
            var usuarioDto = new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Estado = usuario.Estado,
                FechaCreacion = usuario.FechaCreacion
            };

            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.IdUsuario }, usuarioDto);
        }

        // PUT: api/usuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioUpdateDTO usuarioUpdateDto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            // Actualizar propiedades
            usuario.NombreCompleto = usuarioUpdateDto.NombreCompleto ?? usuario.NombreCompleto;
            usuario.NombreUsuario = usuarioUpdateDto.NombreUsuario ?? usuario.NombreUsuario;












            // Opcional: Actualizar contraseña si se proporciona una nueva
            if (!string.IsNullOrEmpty(usuarioUpdateDto.Contrasena))
            {
                //usuario.Contrasena = BCrypt.Net.BCrypt.HashPassword(usuarioUpdateDto.Contrasena);
                usuario.Contrasena = usuarioUpdateDto.Contrasena;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Usuarios.Any(e => e.IdUsuario == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // Estándar HTTP 204 para actualizaciones exitosas
        }

        // DELETE: api/usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            // Borrado lógico: Cambiamos el estado en lugar de eliminar el registro
            usuario.Estado = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
