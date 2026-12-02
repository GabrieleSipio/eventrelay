using EventRelay.Infrastructure.Persistence;
using EventRelay.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();
builder.AddSqlServerDbContext<EventRelayDbContext>("eventrelaydb");

var host = builder.Build();
host.Run();
