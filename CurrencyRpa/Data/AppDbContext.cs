using Microsoft.EntityFrameworkCore;
using CurrencyRpa.Models;

namespace CurrencyRpa.Data;

public class AppDbContext : DbContext
{
    public DbSet<CurrencyQuote> CurrencyQuotes { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}