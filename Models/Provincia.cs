using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pluviometros_API.Models
{
    public partial class Provincia
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = null!;

        [InverseProperty(nameof(Productore.Provincia))]
        public virtual ICollection<Productore> Productores { get; set; } = new List<Productore>();
    }
}
