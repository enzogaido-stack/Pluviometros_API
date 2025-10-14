namespace Pluviometros_API.DTOs
{
    public class RegistroDatoDto
    {
        public int Id { get; set; }
        public int ProductorId { get; set; }
        public string ProductorNombre { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public long Dni { get; set; }
        public string Telefono { get; set; } = null!;
    }

    public class RegistroDatoCreateDto
    {
        public int ProductorId { get; set; }
        public string Nombre { get; set; } = null!;
        public long Dni { get; set; }
        public string Telefono { get; set; } = null!;
    }

    public class RegistroDatoUpdateDto
    {
        public string? Nombre { get; set; }
        public long? Dni { get; set; }
        public string? Telefono { get; set; }
    }
    public class RegistroDatoDeleteDto
    {
        public int Id { get; set; }
    }
}
