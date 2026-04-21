using System.Text.Json;
using CurrencyRpa.Models;
using Polly;
using Polly.Retry;

namespace CurrencyRpa.Services;

public class CurrencyFetcherService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CurrencyFetcherService> _logger;
    private const string Url = "https://economia.awesomeapi.com.br/json/last/USD-BRL,EUR-BRL,BTC-BRL";

    private readonly ResiliencePipeline _pipeline;

    public CurrencyFetcherService(HttpClient httpClient, ILogger<CurrencyFetcherService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential,
                OnRetry = args =>
                {
                    _logger.LogWarning("Retry {Attempt} after error: {Exception}",
                        args.AttemptNumber, args.Outcome.Exception?.Message);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    public async Task<List<CurrencyQuote>> FetchAsync()
    {
        _logger.LogInformation("Fetching currency data at {Time}", DateTime.UtcNow);

        return await _pipeline.ExecuteAsync(async ct =>
        {
            var response = await _httpClient.GetStringAsync(Url, ct);

            var raw = JsonSerializer.Deserialize<Dictionary<string, AwesomeApiResponse>>(response);

            if (raw is null) return [];

            return raw.Values.Select(q => new CurrencyQuote
            {
                Code = q.Code,
                CodeIn = q.CodeIn,
                Bid = decimal.Parse(q.Bid, System.Globalization.CultureInfo.InvariantCulture),
                Ask = decimal.Parse(q.Ask, System.Globalization.CultureInfo.InvariantCulture),
                CapturedAt = DateTime.UtcNow
            }).ToList();
        });
    }
}