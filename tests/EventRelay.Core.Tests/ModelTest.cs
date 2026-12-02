using EventRelay.Core.Models;

using Microsoft.Extensions.Time.Testing;

namespace EventRelay.Core.Tests
{
    public class ModelTest
    {
        [Fact]
        public void Event_create_with_empty_type_throws_exception()
        {
            var time = new FakeTimeProvider();
            Assert.Throws<ArgumentException>(() => Event.Create(Guid.NewGuid(), "", "payload", "idempotencyKey", "requestHash", time));
        }

        [Fact]
        public void Event_receivedAt_comes_from_time_provider()
        {
            var now = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
            var time = new FakeTimeProvider(now);

            var evt = Event.Create(Guid.NewGuid(), "order.paid", "{}", "key-1", "HASH", time);

            Assert.Equal(now, evt.ReceivedAt);
        }
        [Fact]
        public void Event_empty_payload_throws_exception()
        {
            var time = new FakeTimeProvider();
            Assert.Throws<ArgumentException>(() => Event.Create(Guid.NewGuid(), "order.paid", "", "idempotencyKey", "requestHash", time));
        }

        [Fact]
        public void Event_different_ids_are_generated_for_different_events()
        {
            var time = new FakeTimeProvider();
            var evt1 = Event.Create(Guid.NewGuid(), "order.paid", "{}", "key-1", "HASH", time);
            var evt2 = Event.Create(Guid.NewGuid(), "order.paid", "{}", "key-2", "HASH", time);
            Assert.NotEqual(evt1.Id, evt2.Id);
        }

        [Fact]
        public void Tenant_create_with_empty_name_throws_exception()
        {
            var time = new FakeTimeProvider();
            Assert.Throws<ArgumentException>(() => Tenant.Create("", "apiKeyHash", time));
        }

        [Fact]
        public void Tenant_create_with_empty_apiKeyHash_throws_exception()
        {
            var time = new FakeTimeProvider();
            Assert.Throws<ArgumentException>(() => Tenant.Create("Tenant Name", "", time));
        }

        [Fact]
        public void Tenant_create_with_null_time_provider_throws_exception()
        {
            Assert.Throws<ArgumentNullException>(() => Tenant.Create("Tenant Name", "apiKeyHash", null!));
        }
    }
}
