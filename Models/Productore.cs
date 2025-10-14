using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pluviometros_API.Models
{
    public partial class Productore
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nombre_productor")]
        public string NombreProductor { get; set; } = null!;

        [Column("provincia_id")]
        public int ProvinciaId { get; set; }

        // 🔹 Relaciones
        [InverseProperty(nameof(LecturasPluviometro.Productor))]
        public virtual ICollection<LecturasPluviometro> LecturasPluviometros { get; set; } = new List<LecturasPluviometro>();

        [ForeignKey(nameof(ProvinciaId))]
        [InverseProperty(nameof(Provincia.Productores))]
        public virtual Provincia Provincia { get; set; } = null!;

        [InverseProperty(nameof(Registrodato.Productor))]
        public virtual ICollection<Registrodato> Registrodatos { get; set; } = new List<Registrodato>();
    }
}
