var builder = DistributedApplication.CreateBuilder(args);

// Password fisse lette dagli user secrets dell'AppHost.
// Con un volume persistente la password non deve cambiare tra un avvio e l'altro.
var sqlPassword = builder.AddParameter("sql-password", secret: true);
var rabbitUser = builder.AddParameter("messaging-username", secret: true);
var rabbitPassword = builder.AddParameter("messaging-password", secret: true);

var sql = builder.AddSqlServer("sql", sqlPassword, port: 14330)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);
var db = sql.AddDatabase("eventrelaydb");

var messaging = builder.AddRabbitMQ("messaging", rabbitUser, rabbitPassword)
    .WithDataVolume()
    .WithManagementPlugin()
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddDotnetProject("api", "../EventRelay.Api/EventRelay.Api.csproj")
    .WithReference(db).WaitFor(db)
    .WithReference(messaging).WaitFor(messaging);

builder.AddDotnetProject("worker", "../EventRelay.Worker/EventRelay.Worker.csproj")
    .WithReference(db).WaitFor(db)
    .WithReference(messaging).WaitFor(messaging);

builder.Build().Run();