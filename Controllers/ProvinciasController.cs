using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Data;
using Pluviometros_API.DTOs;

namespace Pluviometros_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvinciasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ProvinciasController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Obtener provincias paginadas
        [HttpGet("GetListaProvincias")]
        public async Task<IActionResult> GetProvincias(int page = 1, int pageSize = 5)
        {
            var query = _db.Provincias
                .Select(p => new ProvinciasDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre
                });

            var total = await query.CountAsync();
            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new { total, page, pageSize, data });
        }

        [HttpPost("CrearProvincia")]
        public async Task<IActionResult> CreateProvincia(ProvinciaCreateDto dto)
        {
            var nueva = new Models.Provincia
            {
                Nombre = dto.Nombre
            };

            _db.Provincias.Add(nueva);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Provincia creada", Id = nueva.Id });
        }

        [HttpPut("ActualizarProvincia/{id}")]
        public async Task<IActionResult> UpdateProvincia(int id, ProvinciaUpdateDto dto)
        {
            var provincia = await _db.Provincias.FindAsync(id);
            if (provincia == null) return NotFound(new { Message = "Provincia no encontrada" });

            provincia.Nombre = dto.Nombre;
            _db.Provincias.Update(provincia);
            await _db.SaveChangesAsync();
            return Ok(new { Message = "Provincia actualizada" });
        }

        [HttpDelete("EliminarProvincia/{id}")]
        public async Task<IActionResult> DeleteProvincia(int id)
        {
            var provincia = await _db.Provincias.FindAsync(id);
            if (provincia == null) return NotFound(new { Message = "Provincia no encontrada" });

            _db.Provincias.Remove(provincia);
            await _db.SaveChangesAsync();
            return Ok(new { Message = "Provincia eliminada" });
        }
    }
}
