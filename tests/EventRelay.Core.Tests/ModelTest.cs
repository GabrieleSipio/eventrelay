using System;
using System.Collections.Generic;
using System.Text;

using EventRelay.Core.Models;

using Microsoft.Extensions.Time.Testing;

namespace EventRelay.Core.Tests;

public class ModelTest
{
    [Fact]
    public void Create_with_empty_type_throws_exception()
    {
        var time = new FakeTimeProvider();
        Assert.Throws<ArgumentException>(() => Event.Create(Guid.NewGuid(), "", "payload", "idempotencyKey", "requestHash", time));
    }

    [Fact]
    public void ReceivedAt_comes_from_time_provider()
    {
        var now = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
        var time = new FakeTimeProvider(now);

        var evt = Event.Create(Guid.NewGuid(), "order.paid", "{}", "key-1", "HASH", time);

        Assert.Equal(now, evt.ReceivedAt);
    }
    [Fact]
    public void Empty_payload_throws_exception()
    {
        var time = new FakeTimeProvider();
        Assert.Throws<ArgumentException>(() => Event.Create(Guid.NewGuid(), "order.paid", "", "idempotencyKey", "requestHash", time));
    }

    [Fact]
    public void Different_ids_are_generated_for_different_events()
    {
        var time = new FakeTimeProvider();
        var evt1 = Event.Create(Guid.NewGuid(), "order.paid", "{}", "key-1", "HASH", time);
        var evt2 = Event.Create(Guid.NewGuid(), "order.paid", "{}", "key-2", "HASH", time);
        Assert.NotEqual(evt1.Id, evt2.Id);
    }
}
