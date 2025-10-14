using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Data;
using Pluviometros_API.DTOs;
using Pluviometros_API.Models;

namespace Pluviometros_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroDatosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public RegistroDatosController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ GET paginado
        [HttpGet("ListaRegistroDatos")]
        public async Task<IActionResult> GetRegistroDatos(int page = 1, int pageSize = 5)
        {
            var query = _db.Registrodatos
                .Include(r => r.Productor)
                .Select(r => new RegistroDatoDto
                {
                    Id = r.Id,
                    ProductorId = r.ProductorId,
                    ProductorNombre = r.Productor.NombreProductor,
                    Nombre = r.Nombre,
                    Dni = r.Dni,
                    Telefono = r.Telefono
                });

            var total = await query.CountAsync();
            var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new { total, page, pageSize, data });
        }

        // ✅ GET por ID
        [HttpGet("RegistroDato{id}")]
        public async Task<IActionResult> GetRegistroDato(int id)
        {
            var registro = await _db.Registrodatos
                .Include(r => r.Productor)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (registro == null) return NotFound();

            return Ok(new RegistroDatoDto
            {
                Id = registro.Id,
                ProductorId = registro.ProductorId,
                ProductorNombre = registro.Productor.NombreProductor,
                Nombre = registro.Nombre,
                Dni = registro.Dni,
                Telefono = registro.Telefono
            });
        }

        // ✅ POST
        [HttpPost("CrearRegistroDato")]
        public async Task<IActionResult> CreateRegistroDato(RegistroDatoCreateDto dto)
        {
            var nuevo = new Registrodato
            {
                ProductorId = dto.ProductorId,
                Nombre = dto.Nombre,
                Dni = dto.Dni,
                Telefono = dto.Telefono
            };

            _db.Registrodatos.Add(nuevo);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "RegistroDato creado", Id = nuevo.Id });
        }

        // ✅ PUT
        [HttpPut("ActualizarRegistroDato{id}")]
        public async Task<IActionResult> UpdateRegistroDato(int id, RegistroDatoUpdateDto dto)
        {
            var registro = await _db.Registrodatos.FindAsync(id);
            if (registro == null) return NotFound();

            if (!string.IsNullOrEmpty(dto.Nombre)) registro.Nombre = dto.Nombre;
            if (dto.Dni.HasValue) registro.Dni = dto.Dni.Value;
            if (!string.IsNullOrEmpty(dto.Telefono)) registro.Telefono = dto.Telefono;

            await _db.SaveChangesAsync();
            return Ok(new { Message = "RegistroDato actualizado" });
        }

        // ✅ DELETE
        [HttpDelete("EliminarRegistroDato{id}")]
        public async Task<IActionResult> DeleteRegistroDato(int id)
        {
            var registro = await _db.Registrodatos.FindAsync(id);
            if (registro == null) return NotFound();

            _db.Registrodatos.Remove(registro);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "RegistroDato eliminado" });
        }
    }
}
