using EventRelay.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddSqlServerDbContext<EventRelayDbContext>("eventrelaydb");

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapGet("/", () => "EventRelay API");

app.Run();