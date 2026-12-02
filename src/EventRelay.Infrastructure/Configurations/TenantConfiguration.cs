using EventRelay.Core.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventRelay.Infrastructure.Configurations
{
    internal sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("Tenants");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id)
                .ValueGeneratedNever();

            builder.Property(t => t.Name)
                .HasMaxLength(200)
                .IsUnicode(true);

            builder.Property(t => t.ApiKeyHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength();
            builder.HasIndex(t => t.ApiKeyHash).IsUnique();
        }
    }
}