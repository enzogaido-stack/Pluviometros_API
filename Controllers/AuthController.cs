using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Data;
using Pluviometros_API.DTOs;
using Pluviometros_API.Models;
using BC = BCrypt.Net.BCrypt;

namespace Pluviometros_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AuthController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Solo login
        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthLoginDTO dto)
        {
            // Buscar usuario
            var user = await _db.Set<Usuario>().FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            if (user.PasswordHash != dto.Password)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            // Login correcto
            return Ok(new
            {
                message = "Login exitoso",
                user = new { user.Id, user.Username }
            });
        }
    }
}
