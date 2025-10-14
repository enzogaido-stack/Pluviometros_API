namespace Pluviometros_API.DTOs
{
    public class ProductoresDto
    {
        public int Id { get; set; }
        public string NombreProductor { get; set; } = null!;
        public int ProvinciaId { get; set; }
        public string ProvinciaNombre { get; set; } = null!;
    }

    public class ProductoresCreateDto
    {
        public string NombreProductor { get; set; } = null!;
        public int ProvinciaId { get; set; }
    }

    public class ProductoresUpdateDto
    {
        public string? NombreProductor { get; set; }
        public int? ProvinciaId { get; set; }
    }
    public class ProductoresDeleteDto
    {
        public int Id { get; set; }
    }
}
