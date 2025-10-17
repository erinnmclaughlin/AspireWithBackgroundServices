namespace AspireApp1.WorkerServiceFixed;

public class Worker : BackgroundService
{
    private readonly IHostApplicationLifetime _appLifetime;
    private readonly ILogger<Worker> _logger;

    public Worker(IHostApplicationLifetime appLifetime, ILogger<Worker> logger)
    {
        _appLifetime = appLifetime;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        for (var i = 0; i < 5; i++)
        {
            _logger.LogInformation("Logging {Number} of 5 messages.", i + 1);
            await Task.Delay(1000, stoppingToken);
        }

        _logger.LogInformation("Worker is stopping.");
        _appLifetime.StopApplication();
    }
}
