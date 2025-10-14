using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class N8nChatGoodappsInasistencia
{
    public int Id { get; set; }

    public string SessionId { get; set; } = null!;

    public string Message { get; set; } = null!;
}
