using CurrencyRpa.Data;
using CurrencyRpa.Services;
using CurrencyRpa.Workers;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<CurrencyFetcherService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=/app/data/currency.db"));

builder.Services.AddScoped<AppDbContext>();
builder.Services.AddSingleton<CurrencyFetcherService>();
builder.Services.AddHostedService<CurrencyWorker>();

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

await host.RunAsync();