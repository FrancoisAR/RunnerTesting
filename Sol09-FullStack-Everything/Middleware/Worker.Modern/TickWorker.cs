using Core.Modern;

namespace Worker.Modern;

public class TickWorker : BackgroundService
{
    private readonly ILogger<TickWorker> _logger;
    private readonly Greeter _greeter = new();

    public TickWorker(ILogger<TickWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation(_greeter.Greet("Worker.Modern"));
            }
            await Task.Delay(5000, stoppingToken);
        }
    }
}
