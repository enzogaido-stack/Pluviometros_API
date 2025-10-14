namespace Pluviometros_API.DTOs
{
    public class LecturaMapaDTO
    {
        public int Id { get; set; }
        public decimal Mm { get; set; }
        public string Color { get; set; } = string.Empty;
        public double Lat { get; set; }
        public double Lng { get; set; }

        // ✅ Fecha como string (sin hora)
        public string Fecha { get; set; } = string.Empty;

        // ✅ Nombre del productor
        public string ProductorNombre { get; set; } = string.Empty;
    }
}
