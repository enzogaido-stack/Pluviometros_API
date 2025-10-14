using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Data;
using Pluviometros_API.DTOs;
using Pluviometros_API.Models;

namespace Pluviometros_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LecturaPluviometrosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public LecturaPluviometrosController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ GET paginado
        [HttpGet("ListaLecturas")]
        public async Task<IActionResult> GetLecturas(int page = 1, int pageSize = 5)
        {
            var query = _db.LecturasPluviometros
                .Include(l => l.Productor)
                .Include(l => l.Registrodatos)
                .Select(l => new LecturaPluviometrosDto
                {
                    Id = l.Id,
                    RegistrodatosId = l.RegistrodatosId,
                    RegistroNombre = l.Registrodatos.Nombre,
                    ProductorId = l.ProductorId,
                    ProductorNombre = l.Productor.NombreProductor,
                    Fecha = l.Fecha,
                    Latitud = l.Latitud,
                    Longitud = l.Longitud,
                    MilimetrosLluvia = l.MilimetrosLluvia,
                    NumeroVinculado = l.NumeroVinculado
                });

            var total = await query.CountAsync();
            var data = await query.OrderByDescending(l => l.Fecha)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync();

            return Ok(new { total, page, pageSize, data });
        }

        // ✅ GET por ID
        [HttpGet("Lectura{id}")]
        public async Task<IActionResult> GetLectura(int id)
        {
            var lectura = await _db.LecturasPluviometros
                .Include(l => l.Productor)
                .Include(l => l.Registrodatos)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lectura == null) return NotFound();

            return Ok(new LecturaPluviometrosDto
            {
                Id = lectura.Id,
                RegistrodatosId = lectura.RegistrodatosId,
                RegistroNombre = lectura.Registrodatos.Nombre,
                ProductorId = lectura.ProductorId,
                ProductorNombre = lectura.Productor.NombreProductor,
                Fecha = lectura.Fecha,
                Latitud = lectura.Latitud,
                Longitud = lectura.Longitud,
                MilimetrosLluvia = lectura.MilimetrosLluvia,
                NumeroVinculado = lectura.NumeroVinculado
            });
        }

        // ✅ POST (RegistrodatosId se asigna automático según el ProductorId)
        [HttpPost("CrearLectura")]
        public async Task<IActionResult> CreateLectura(LecturasPluviometrosCreateDto dto)
        {
            // Buscar un registro asociado al ProductorId
            var registro = await _db.Registrodatos
                .FirstOrDefaultAsync(r => r.ProductorId == dto.ProductorId);

            if (registro == null)
            {
                return BadRequest(new { Message = "No existe un registro asociado a ese productor" });
            }

            var nueva = new LecturasPluviometro
            {
                RegistrodatosId = registro.Id,  // ✅ se asigna automáticamente
                ProductorId = dto.ProductorId,
                Fecha = dto.Fecha,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                MilimetrosLluvia = dto.MilimetrosLluvia,
                NumeroVinculado = dto.NumeroVinculado
            };

            _db.LecturasPluviometros.Add(nueva);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Lectura creada", Id = nueva.Id });
        }

        // ✅ PUT
        [HttpPut("ActualizarLectura{id}")]
        public async Task<IActionResult> UpdateLectura(int id, LecturasPluviometrosUpdateDto dto)
        {
            var lectura = await _db.LecturasPluviometros.FindAsync(id);
            if (lectura == null) return NotFound();

            lectura.Fecha = dto.Fecha;
            lectura.Latitud = dto.Latitud;
            lectura.Longitud = dto.Longitud;
            lectura.MilimetrosLluvia = dto.MilimetrosLluvia;
            lectura.NumeroVinculado = dto.NumeroVinculado;

            await _db.SaveChangesAsync();
            return Ok(new { Message = "Lectura actualizada" });
        }

        // ✅ DELETE
        [HttpDelete("EliminarLectura{id}")]
        public async Task<IActionResult> DeleteLectura(int id)
        {
            var lectura = await _db.LecturasPluviometros.FindAsync(id);
            if (lectura == null) return NotFound();

            _db.LecturasPluviometros.Remove(lectura);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Lectura eliminada" });
        }
    }
}
