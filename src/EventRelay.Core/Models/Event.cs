using System;
using System.Collections.Generic;
using System.Text;

namespace EventRelay.Core.Models;


public class Event
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = null!;
    public DateTimeOffset ReceivedAt { get; private set; }
    public Guid TenantId { get; set; }
    public string EventType { get; private set; } = null!;
    public string Payload { get; private set; } = null!;
    public string IdempotencyKey { get; private set; } = null!;
    public string RequestHash { get; private set; } = null!;

    private Event() { } 

    public static Event Create(Guid tenantId, string type, string payload,
                               string idempotencyKey, string requestHash,
                               TimeProvider timeProvider)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestHash);

        return new Event
        {
            Id = Guid.CreateVersion7(),
            Type = type,
            ReceivedAt = timeProvider.GetUtcNow(),
            TenantId = tenantId,
            EventType = type,
            Payload = payload,
            IdempotencyKey = idempotencyKey,
            RequestHash = requestHash
        };
    }
}