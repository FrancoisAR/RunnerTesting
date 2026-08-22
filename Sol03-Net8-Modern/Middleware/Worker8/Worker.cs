using Data8;

namespace Worker8;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly GreetingRepository _repository = new();

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation(_repository.GreetAndRemember("Worker8"));
            }
            await Task.Delay(5000, stoppingToken);
        }
    }
}
