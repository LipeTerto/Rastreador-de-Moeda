using Microsoft.EntityFrameworkCore;
using CurrencyApi.Models;

namespace CurrencyApi.Data;

public class AppDbContext : DbContext
{
    public DbSet<CurrencyQuote> CurrencyQuotes { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}