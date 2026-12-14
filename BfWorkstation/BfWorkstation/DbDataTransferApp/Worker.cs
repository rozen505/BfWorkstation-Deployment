using Microsoft.Extensions.Hosting;

namespace DbDataTransferApp;

public class Worker : BackgroundService
{
    private readonly IHost _host;

    public Worker(IHost host)
    {
        _host = host;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(Timeout.Infinite);

        await _host.StopAsync();
    }
}
