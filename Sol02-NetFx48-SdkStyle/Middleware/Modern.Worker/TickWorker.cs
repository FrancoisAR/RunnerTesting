using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Modern.Utils;

namespace Modern.Worker
{
    /// <summary>Microsoft.Extensions.Hosting generic host BackgroundService running on net48 (SDK-style csproj).</summary>
    public class TickWorker : BackgroundService
    {
        private readonly ILogger<TickWorker> _logger;
        private readonly GreetingFormatter _formatter = new GreetingFormatter();

        public TickWorker(ILogger<TickWorker> logger)
        {
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(_formatter.FormatShout("Modern.Worker"));
            return Task.CompletedTask;
        }
    }
}
