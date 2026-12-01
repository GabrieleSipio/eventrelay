using System;
using System.Collections.Generic;
using System.Text;

namespace EventRelay.Core.Models;

public class Event
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public required string Type { get; set; }
    public required string Payload { get; set; }
    public required string IdempotencyKey { get; set; }
    public required string RequestHash { get; set; }
    public DateTime ReceivedAt { get; set; }
}
