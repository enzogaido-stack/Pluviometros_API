using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class Migration1
{
    public string Version { get; set; } = null!;

    public DateTime InsertedAt { get; set; }
}
