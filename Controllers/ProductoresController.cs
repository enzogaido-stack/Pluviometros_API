using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Data;
using Pluviometros_API.DTOs;
using Pluviometros_API.Models;

namespace Pluviometros_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoresController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ProductoresController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ GET paginado
        [HttpGet("ListaProductores")]
        public async Task<IActionResult> GetProductores(int page = 1, int pageSize = 5)
        {
            var query = _db.Productores
                .Include(p => p.Provincia)
                .Select(p => new ProductoresDto
                {
                    Id = p.Id,
                    NombreProductor = p.NombreProductor,
                    ProvinciaId = p.ProvinciaId,
                    ProvinciaNombre = p.Provincia.Nombre
                });

            var total = await query.CountAsync();
            var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new { total, page, pageSize, data });
        }

        // ✅ GET por ID
        [HttpGet("Productor{id}")]
        public async Task<IActionResult> GetProductor(int id)
        {
            var productor = await _db.Productores
                .Include(p => p.Provincia)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (productor == null) return NotFound();

            return Ok(new ProductoresDto
            {
                Id = productor.Id,
                NombreProductor = productor.NombreProductor,
                ProvinciaId = productor.ProvinciaId,
                ProvinciaNombre = productor.Provincia.Nombre
            });
        }

        // ✅ POST
        [HttpPost("CrearProductor")]
        public async Task<IActionResult> CreateProductor(ProductoresCreateDto dto)
        {
            var nuevo = new Productore
            {
                NombreProductor = dto.NombreProductor,
                ProvinciaId = dto.ProvinciaId
            };

            _db.Productores.Add(nuevo);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Productor creado", Id = nuevo.Id });
        }

        // ✅ PUT
        [HttpPut("ActualizarProductor{id}")]
        public async Task<IActionResult> UpdateProductor(int id, ProductoresUpdateDto dto)
        {
            var productor = await _db.Productores.FindAsync(id);
            if (productor == null) return NotFound();

            if (dto.NombreProductor != null) productor.NombreProductor = dto.NombreProductor;
            if (dto.ProvinciaId.HasValue) productor.ProvinciaId = dto.ProvinciaId.Value;

            await _db.SaveChangesAsync();
            return Ok(new { Message = "Productor actualizado" });
        }

        // ✅ DELETE físico o lógico?
        [HttpDelete("EliminarProductor{id}")]
        public async Task<IActionResult> DeleteProductor(int id)
        {
            var productor = await _db.Productores.FindAsync(id);
            if (productor == null) return NotFound();

            _db.Productores.Remove(productor);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Productor eliminado" });
        }
    }
}
