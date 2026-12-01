using System;
using System.Collections.Generic;
using System.Text;

namespace EventRelay.Core.Models
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string ApiKeyHash { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
