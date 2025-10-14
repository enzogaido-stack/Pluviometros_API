using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class N8nChatInstagramGoodapp
{
    public int Id { get; set; }

    public string SessionId { get; set; } = null!;

    public string Message { get; set; } = null!;

    public int? EstadoId { get; set; }

    public string? NombreContacto { get; set; }

    public DateTime? UltimaInteraccion { get; set; }

    public string? Notas { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual PipelineEstado? Estado { get; set; }
}
