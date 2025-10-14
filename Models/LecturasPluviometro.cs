using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pluviometros_API.Models
{
    public partial class LecturasPluviometro
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("registrodatos_id")]
        public int RegistrodatosId { get; set; }

        [Column("productor_id")]
        public int ProductorId { get; set; }

        [Column("fecha")]
        public DateTime Fecha { get; set; }

        [Column("latitud")]
        public decimal Latitud { get; set; }

        [Column("longitud")]
        public decimal Longitud { get; set; }

        [Column("milimetros_lluvia")]
        public decimal MilimetrosLluvia { get; set; }

        [Column("numero_vinculado")]
        public string NumeroVinculado { get; set; } = null!;

        // 🔹 Relaciones explícitas
        [ForeignKey(nameof(ProductorId))]
        [InverseProperty(nameof(Productore.LecturasPluviometros))]
        public virtual Productore Productor { get; set; } = null!;

        [ForeignKey(nameof(RegistrodatosId))]
        [InverseProperty(nameof(Registrodato.LecturasPluviometros))]
        public virtual Registrodato Registrodatos { get; set; } = null!;
    }
}
