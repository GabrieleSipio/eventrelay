using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EventRelay.Infrastructure.Persistence
{
    internal sealed class EventRelayDbContextFactory : IDesignTimeDbContextFactory<EventRelayDbContext>
    {
        public EventRelayDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<EventRelayDbContext>();

            optionsBuilder.UseSqlServer("Server=localhost;Database=eventrelaydb;Trusted_Connection=True");

            return new EventRelayDbContext(optionsBuilder.Options);
        }
    }
}
