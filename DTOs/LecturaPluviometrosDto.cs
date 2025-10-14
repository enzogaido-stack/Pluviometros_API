namespace Pluviometros_API.DTOs
{
    public class LecturaPluviometrosDto
    {
        public int Id { get; set; }
        public int RegistrodatosId { get; set; }
        public int ProductorId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public decimal MilimetrosLluvia { get; set; }
        public string NumeroVinculado { get; set; } = null!;

        // ✅ En lugar de enviar las entidades completas, solo enviamos nombres
        public string ProductorNombre { get; set; } = null!;
        public string RegistroNombre { get; set; } = null!;
    }

    public class LecturasPluviometrosCreateDto
    {
        public int ProductorId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public decimal MilimetrosLluvia { get; set; }
        public string NumeroVinculado { get; set; } = null!;
    }

    public class LecturasPluviometrosUpdateDto
    {
        public DateTime Fecha { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public decimal MilimetrosLluvia { get; set; }
        public string NumeroVinculado { get; set; } = null!;
    }

    public class LecturasPluviometrosDeleteDto
    {
        public int Id { get; set; }
    }
}
