using EventRelay.Core.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventRelay.Infrastructure.Configurations
{
    internal sealed class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.EventType)
                .HasMaxLength(200)
                .IsUnicode(false);

            builder.Property(e => e.Payload)
                .IsUnicode(true);


            builder.Property(e => e.IdempotencyKey)
                .IsUnicode(false)
                .HasMaxLength(256);

            builder.Property(e => e.RequestHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength();

            builder.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique();
        }
    }
}