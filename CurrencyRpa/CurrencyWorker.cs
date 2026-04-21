using CurrencyRpa.Data;
using CurrencyRpa.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CurrencyRpa.Workers;

public class CurrencyWorker : BackgroundService
{
    private readonly ILogger<CurrencyWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly CurrencyFetcherService _fetcher;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);

    public CurrencyWorker(
        ILogger<CurrencyWorker> logger,
        IServiceScopeFactory scopeFactory,
        CurrencyFetcherService fetcher)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _fetcher = fetcher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("CurrencyWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var quotes = await _fetcher.FetchAsync();

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await db.CurrencyQuotes.AddRangeAsync(quotes, stoppingToken);
                await db.SaveChangesAsync(stoppingToken);

                _logger.LogInformation("{Count} quotes saved.", quotes.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during currency fetch cycle.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}