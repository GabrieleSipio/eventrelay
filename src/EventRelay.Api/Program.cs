using EventRelay.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddSqlServerDbContext<EventRelayDbContext>("eventrelaydb");

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<EventRelayDbContext>();
    await dbContext.Database.MigrateAsync();
}
app.MapDefaultEndpoints();
app.MapGet("/", () => "EventRelay API");

app.Run();