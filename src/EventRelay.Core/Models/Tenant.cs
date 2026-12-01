using System;
using System.Collections.Generic;
using System.Text;

namespace EventRelay.Core.Models
{
    public class Tenant
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string ApiKeyHash { get; private set; } = null!;
        public DateTimeOffset CreatedAt { get; private set; }

        private Tenant() { }

        public static Tenant Create(string name, string apiKeyHash, TimeProvider timeProvider)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(apiKeyHash);
            ArgumentNullException.ThrowIfNull(timeProvider);
            return new Tenant
            {
                Id = Guid.CreateVersion7(),
                Name = name,
                ApiKeyHash = apiKeyHash,
                CreatedAt = timeProvider.GetUtcNow()
            };
        }
    }
}
