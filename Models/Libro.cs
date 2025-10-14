using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class Libro
{
    public long IdLibro { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Precio { get; set; }

    public string? Deporte { get; set; }

    public string? Publico { get; set; }

    public bool? Disponible { get; set; }
}
