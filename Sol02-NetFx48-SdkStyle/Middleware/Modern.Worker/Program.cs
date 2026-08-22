using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Modern.Worker;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services => services.AddHostedService<TickWorker>())
    .Build();

await host.StartAsync();
await host.StopAsync();
