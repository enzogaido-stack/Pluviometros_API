using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class TikTok
{
    public long Id { get; set; }

    public string? AccessToken { get; set; }

    public string? RefreshToken { get; set; }

    public string? ClientKey { get; set; }

    public string? ClientSecret { get; set; }
}
