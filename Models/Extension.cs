using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class Extension
{
    public Guid Id { get; set; }

    public string? Type { get; set; }

    public string? Settings { get; set; }

    public string? TenantExternalId { get; set; }

    public DateTime InsertedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Tenant? TenantExternal { get; set; }
}
