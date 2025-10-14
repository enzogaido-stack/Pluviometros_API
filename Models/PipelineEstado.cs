using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class PipelineEstado
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int Orden { get; set; }

    public string? Color { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<N8nChatInstagramGoodapp> N8nChatInstagramGoodapps { get; set; } = new List<N8nChatInstagramGoodapp>();
}
