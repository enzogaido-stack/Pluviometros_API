using Pluviometros_API.Models;

namespace Pluviometros_API.DTOs
{
    public class ProvinciasDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }

    public class ProvinciaCreateDto
    {
        public string Nombre { get; set; } = null!;
    }

    public class ProvinciaUpdateDto
    {
        public string Nombre { get; set; } = null!;
    }

    public class ProvinciaDeleteDto
    {
        public int Id { get; set; }
    }
}
