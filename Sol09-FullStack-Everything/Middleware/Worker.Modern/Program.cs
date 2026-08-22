using Worker.Modern;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<TickWorker>();

var host = builder.Build();
host.Run();
