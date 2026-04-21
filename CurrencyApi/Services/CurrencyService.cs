using CurrencyApi.Data;
using CurrencyApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApi.Services;

public class CurrencyService
{
    private readonly AppDbContext _db;

    public CurrencyService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<CurrencyQuote>> GetLatestAsync()
    {
        return await _db.CurrencyQuotes
            .GroupBy(q => q.Code)
            .Select(g => g.OrderByDescending(q => q.CapturedAt).First())
            .ToListAsync();
    }

    public async Task<List<CurrencyQuote>> GetHistoryAsync(string code)
    {
        return await _db.CurrencyQuotes
            .Where(q => q.Code.ToUpper() == code.ToUpper())
            .OrderByDescending(q => q.CapturedAt)
            .Take(50)
            .ToListAsync();
    }
}