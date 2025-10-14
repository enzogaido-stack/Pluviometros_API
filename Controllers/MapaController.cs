using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Data;
using Pluviometros_API.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Pluviometros_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MapaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MapaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 📌 1. Todas las lecturas con filtros opcionales
        [HttpGet("lecturas")]
        public async Task<IActionResult> GetLecturasMapa(
            DateTime? from = null,
            DateTime? to = null,
            int? productorId = null,
            decimal? minMm = null,
            decimal? maxMm = null)
        {
            var query = _context.LecturasPluviometros
                .Include(l => l.Productor) // 👈 para traer el nombre del productor
                .AsQueryable();

            // filtros por fecha (solo día) -> siempre UTC
            if (from.HasValue)
            {
                var fromUtc = DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc);
                query = query.Where(l => l.Fecha >= fromUtc);
            }

            if (to.HasValue)
            {
                var toUtc = DateTime.SpecifyKind(to.Value.Date, DateTimeKind.Utc);
                query = query.Where(l => l.Fecha <= toUtc);
            }

            // filtro por productor
            if (productorId.HasValue)
                query = query.Where(l => l.ProductorId == productorId.Value);

            // filtro por milímetros
            if (minMm.HasValue)
                query = query.Where(l => l.MilimetrosLluvia >= minMm.Value);

            if (maxMm.HasValue)
                query = query.Where(l => l.MilimetrosLluvia <= maxMm.Value);

            var lecturasDb = await query.ToListAsync();

            var lecturas = lecturasDb.Select(l => new LecturaMapaDTO
            {
                Id = l.Id,
                Mm = l.MilimetrosLluvia,
                Color = GetColor(l.MilimetrosLluvia),
                Lat = (double)l.Latitud,
                Lng = (double)l.Longitud,
                Fecha = l.Fecha.ToString("yyyy-MM-dd"), // 👈 fecha sin hora
                ProductorNombre = l.Productor.NombreProductor // 👈 nombre del productor
            });

            return Ok(lecturas);
        }

        // 📌 2. Una lectura puntual por ID
        [HttpGet("lecturas/{id}")]
        public async Task<IActionResult> GetLecturaById(int id)
        {
            var lecturaDb = await _context.LecturasPluviometros
                .Include(l => l.Productor) // 👈 incluir productor
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lecturaDb == null)
                return NotFound(new { message = $"No se encontró la lectura con ID {id}" });

            var lectura = new LecturaMapaDTO
            {
                Id = lecturaDb.Id,
                Mm = lecturaDb.MilimetrosLluvia,
                Color = GetColor(lecturaDb.MilimetrosLluvia),
                Lat = (double)lecturaDb.Latitud,
                Lng = (double)lecturaDb.Longitud,
                Fecha = lecturaDb.Fecha.ToString("yyyy-MM-dd"), // 👈 fecha sin hora
                ProductorNombre = lecturaDb.Productor.NombreProductor
            };

            return Ok(lectura);
        }

        // 📌 3. Lista de productores para usar en el dropdown
        [HttpGet("productores-select")]
        public async Task<IActionResult> GetProductoresSelect()
        {
            var productores = await _context.Productores
                .Select(p => new { p.Id, p.NombreProductor })
                .ToListAsync();

            return Ok(productores);
        }

        // 📌 Función para asignar color según mm
        private string GetColor(decimal mm)
        {
            if (mm == 0) return "transparent";
            if (mm <= 10) return "#A6CEE3";   // azul claro
            if (mm <= 25) return "#1F78B4";   // azul medio
            if (mm <= 50) return "#33A02C";   // verde
            if (mm <= 75) return "#FFEB3B";   // amarillo
            if (mm <= 100) return "#FF9800";  // naranja
            if (mm <= 200) return "#E31A1C";  // rojo intenso
            return "#6A3D9A";                 // violeta
        }
    }
}
