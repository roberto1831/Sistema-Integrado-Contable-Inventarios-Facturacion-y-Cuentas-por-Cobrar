using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Context;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Backend.Entities.Comun;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context; // Campo para almacenar el DbContext
        private readonly JwtTokenService _jwtTokenService;

        // Constructor que recibe ApplicationDbContext por inyección de dependencias
        /*
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }
        */
        public AuthController(ApplicationDbContext context, JwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == request.Username &&
                                          u.Contrasena == request.Password &&
                                          u.Estado == true);

            if (user == null)
                return Unauthorized("Credenciales inválidas");

            

            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new { Token = token });
        }

        [Authorize]
        [HttpGet("usuario-actual")]
        public IActionResult GetUsuarioActual()
        {
            // Obtener información del usuario autenticado
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var nombreCompleto = User.FindFirst("NombreCompleto")?.Value;

            return Ok(new
            {
                Id = userId,
                Username = username,
                NombreCompleto = nombreCompleto
            });
        }

        [HttpGet("login-google")]
        public IActionResult LoginGoogle()
        {
            // Redirige al usuario al proveedor de Google para que inicie sesión.
            // El 'redirectUri' es la ruta que Google llamará después. Debe coincidir con la configurada en la consola de Google.
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("GoogleCallback") };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-callback")]
        public async Task<IActionResult> GoogleCallback()
        {
            // El sistema de autenticación ya ha validado la respuesta de Google.
            var authenticateResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!authenticateResult.Succeeded)
            {
                return BadRequest("Error al autenticar con Google.");
            }

            // Extraer la información del usuario que Google nos ha enviado.
            var email = authenticateResult.Principal.FindFirstValue(ClaimTypes.Email);
            var nombre = authenticateResult.Principal.FindFirstValue(ClaimTypes.Name);

            // Lógica de negocio:
            // 1. Busca si ya existe un usuario con ese email en tu base de datos.
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == email);

            // 2. Si no existe, créalo.
            if (usuario == null)
            {
                usuario = new Usuario
                {
                    NombreUsuario = email,
                    NombreCompleto = nombre,
                    Contrasena = "EXTERNO", // O alguna contraseña aleatoria segura, ya que no se usará.
                    Estado = true,
                    FechaCreacion = DateTime.Now
                };
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }

            // 3. Genera un token para tu aplicación (puedes reutilizar tu lógica de JWT aquí).
            //var token = "fake-jwt-token-for-" + usuario.NombreUsuario; // REEMPLAZAR con tu lógica de generación de JWT
            var token = _jwtTokenService.GenerateToken(usuario);

            // 4. Redirige al usuario de vuelta a tu frontend, pasándole el token.
            //    La URL 'http://localhost:5173/auth/callback' es una página que crearás en Vue.
            return Redirect($"http://localhost:5173/auth/callback?token={token}");
        }

        /*
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Ahora usas el DbContext para buscar al usuario
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == request.Username && 
                                          u.Contrasena == request.Password && 
                                          u.Estado == true);

            if (user == null)
                return Unauthorized("Credenciales inválidas");

            // En un caso real, generarías un token JWT con la información del usuario
            return Ok(new { Token = "fake-jwt-token-for-" + user.NombreUsuario });
        }
        */
    }

    public class LoginRequest
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; } = string.Empty;
    }

    
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
