using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class PreferenciasMercadoPago
{
    public long Id { get; set; }

    public string? Whatsapp { get; set; }

    public int? IdLibro { get; set; }

    public string? Email { get; set; }

    public string? Domicilio { get; set; }

    public string? Precio { get; set; }

    public string? Estado { get; set; }

    public string? MetodoPago { get; set; }
}
