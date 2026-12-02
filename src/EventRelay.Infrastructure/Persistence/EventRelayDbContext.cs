using EventRelay.Core.Models;
using EventRelay.Infrastructure.Configurations;

using Microsoft.EntityFrameworkCore;

namespace EventRelay.Infrastructure.Persistence
{
    public class EventRelayDbContext(DbContextOptions<EventRelayDbContext> options)
        : DbContext(options)
    {
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<Event> Events => Set<Event>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new TenantConfiguration());
            modelBuilder.ApplyConfiguration(new EventConfiguration());
        }
    }
}