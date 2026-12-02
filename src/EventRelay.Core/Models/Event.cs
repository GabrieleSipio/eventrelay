namespace EventRelay.Core.Models
{

    public class Event
    {
        public Guid Id { get; private set; }
        public DateTimeOffset ReceivedAt { get; private set; }
        public Guid TenantId { get; private set; }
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
            ArgumentNullException.ThrowIfNull(timeProvider);

            return new Event
            {
                Id = Guid.CreateVersion7(),
                ReceivedAt = timeProvider.GetUtcNow(),
                TenantId = tenantId,
                EventType = type,
                Payload = payload,
                IdempotencyKey = idempotencyKey,
                RequestHash = requestHash
            };
        }
    }
}