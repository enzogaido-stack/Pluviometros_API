using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models
{
    public partial class Registrodato
    {
        public int Id { get; set; }

        public int ProductorId { get; set; }

        public string Nombre { get; set; } = null!;

        public long Dni { get; set; }

        public string Telefono { get; set; } = null!;

        // 👇 Relación clara con LecturasPluviometro
        public virtual ICollection<LecturasPluviometro> LecturasPluviometros { get; set; } = new List<LecturasPluviometro>();

        public virtual Productore Productor { get; set; } = null!;
    }
}
