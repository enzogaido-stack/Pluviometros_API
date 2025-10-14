using System;
using System.Collections.Generic;

namespace Pluviometros_API.Models;

public partial class Tenant1
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? ExternalId { get; set; }

    public string? JwtSecret { get; set; }

    public int? MaxConcurrentUsers { get; set; }

    public int? MaxEventsPerSecond { get; set; }

    public string? PostgresCdcDefault { get; set; }

    public int? MaxBytesPerSecond { get; set; }

    public int? MaxChannelsPerClient { get; set; }

    public int? MaxJoinsPerSecond { get; set; }

    public DateTime InsertedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
